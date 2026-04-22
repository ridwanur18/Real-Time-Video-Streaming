using System.Net;
using System.Net.Sockets;
using Microsoft.Extensions.Logging;
using OpenCvSharp;

namespace Server
{
    class TcpFrameServer
    {
        private TcpListener _tcpListener;
        private Mat? _latestFrame;
        private ILogger<TcpFrameServer> _logger;
        private readonly object _frameLock = new object();
        private bool _running = true;
        private int _port;
        // private IPAddress _localAddr;

        public TcpFrameServer(ILogger<TcpFrameServer> logger)
        {
            _logger = logger;
            _port = 13000;
            // _localAddr = IPAddress.Parse("127.0.0.1");
        }

        public void StartServer()
        {   
            // intialize server and start
            _tcpListener = new TcpListener(IPAddress.Any, _port);
            _tcpListener.Start();

            _logger.LogInformation("Server listening on port: {Port}", _port);

            // using keyword because TcpClient is IDisposable so we need to dispose it after using it
            // accept client connection
            // using TcpClient tcpClient = await _tcpListener.AcceptTcpClientAsync();

            // not using 'using' anymore because tcpClient might get disposed while HandleClientAsync is still using it or before display flow ends
            TcpClient tcpClient = _tcpListener.AcceptTcpClient();
            _logger.LogInformation("Connected!");

            Task receiverTask = Task.Run(() => HandleClientAsync(tcpClient));

            DisplayLoop();

            _running = false;
            receiverTask.Wait();
        }

        private async Task HandleClientAsync(TcpClient client)
        {
            // use the client and stream and dispose
            using (client)
            using (var stream = client.GetStream())
            {
                while (_running)
                {
                    // byte array to read the sent frame length
                    byte[] lengthBuffer = new byte[4];

                    bool lengthRead = await ReadExactlyAsync(stream, lengthBuffer, 4);
                    if (!lengthRead)
                    {
                        _logger.LogWarning("Client disconnected while reading frame length");
                        _running = false;
                        break;
                    }

                    // convert byte array to regular int
                    int frameLength = BitConverter.ToInt32(lengthBuffer, 0);

                    if (frameLength <= 0)
                    {
                        _logger.LogWarning("Invalid frame length.");
                        _running = false;
                        break;
                    }

                    // byte array to read sent frame using the frame length
                    byte[] frameBuffer = new byte[frameLength];

                    bool frameRead = await ReadExactlyAsync(stream, frameBuffer, frameLength);
                    if (!frameRead)
                    {
                        _logger.LogInformation("Client disconnected while reading frame data");
                        _running = false;
                        break;
                    }

                    // read the frame by decoding the frame buffer
                    Mat decodedFrame = Cv2.ImDecode(frameBuffer, ImreadModes.Color);

                    if (decodedFrame.Empty())
                    {
                        _logger.LogInformation("Decoded frame was empty.");
                        decodedFrame.Dispose();
                        continue;
                    }

                    // lock prevents the display loop and receiver loop from touching _latestFrame at the same time
                    lock (_frameLock)
                    {
                        // gets rid of old frame if there is any
                        _latestFrame?.Dispose();
                        _latestFrame = decodedFrame;
                    }
                }
            }
        }
        
        // this function ensures all the TCP packets are read to form a full frame (as frame data sent in packets)
        private async Task<bool> ReadExactlyAsync(NetworkStream stream, byte[] buffer, int totalBytesToRead)
        {
            int totalRead = 0;

            while (totalRead < totalBytesToRead)
            {
                int bytesRead = await stream.ReadAsync(buffer, totalRead, totalBytesToRead - totalRead);

                if (bytesRead == 0)
                {
                    return false;
                }

                totalRead += bytesRead;
            }

            return true;
        }

        private void DisplayLoop()
        {
            while (_running)
            {
                Mat? frameToShow = null;

                // if there is a latest frame, clone it then show it outside lock, then dispose
                lock (_frameLock)
                {
                    if (_latestFrame != null && !_latestFrame.Empty())
                    {
                        frameToShow = _latestFrame.Clone();
                    }
                }

                if (frameToShow != null)
                {
                    Cv2.ImShow("Server Stream", frameToShow);
                    frameToShow.Dispose();
                }

                int key = Cv2.WaitKey(1) & 0xFF;
                if (key == 'q' || key == 'Q' || key == 27)
                {
                    _running = false;
                    break;
                }
            }

            Cv2.DestroyAllWindows();

            lock (_frameLock)
            {
                _latestFrame?.Dispose();
                _latestFrame = null;
            }
        }
    }
}