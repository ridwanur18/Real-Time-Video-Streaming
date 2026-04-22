using OpenCvSharp;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Client.Services;
using Client.Interfaces;

namespace Client;

public class ClientPipeline
{
    private readonly IFrameEncoder _frameEncoder;
    private readonly IFrameSender _frameSender;
    private readonly ILogger<ClientPipeline> _logger;
    // network stats variables
    private Stopwatch statsTimer = Stopwatch.StartNew();
    private int framesSentInInterval = 0;
    private long payloadBytesInterval = 0;
    private long totalBytesInterval = 0;

    public ClientPipeline(IFrameEncoder frameEncoder, IFrameSender frameSender, ILogger<ClientPipeline> logger)
    {
        _frameEncoder = frameEncoder;
        _frameSender = frameSender;
        _logger = logger;
    }

    private void NetworkStats(byte[] buffer)
    {   

        framesSentInInterval++;
        payloadBytesInterval += buffer.Length;
        totalBytesInterval += buffer.Length + 4;

        if (statsTimer.Elapsed.TotalSeconds >= 1.0)
        {
            double elapsedSeconds = statsTimer.Elapsed.TotalSeconds;
            double fps = framesSentInInterval / elapsedSeconds;
            double frameSizeKB = framesSentInInterval > 0
                ? (payloadBytesInterval / (double) framesSentInInterval) / 1024.0
                    : 0;
            double bandwidthMbps = (totalBytesInterval * 8.0) / elapsedSeconds / 1_000_000.0;

            _logger.LogInformation(
                "FPS: {Fps:F1} | Avg Frame Size: {FrameSizeKB:F1} KB | Bandwidth: {BandwidthMbps:F2} Mbps",
                    fps,
                    frameSizeKB,
                    bandwidthMbps
                );

            framesSentInInterval = 0;
            payloadBytesInterval = 0;
            totalBytesInterval = 0;
            statsTimer.Restart();
        }
    }

    public void Run()
    {
        VideoCapture camera = new VideoCapture(0);
            if (!camera.IsOpened())
            {
                _logger.LogWarning("Failed to open camera.");
                return;
            }

        Mat frame = new Mat();

        while (true)
        {
            camera.Read(frame);

            if (frame.Empty())
            {
                _logger.LogWarning("Frame empty.");
                continue;
            }

            /* not requred as this has been delegated to JpegFrameEncoder as well
            Cv2.ImEncode(".jpg", frame, out byte[] buffer, encodeParams);
            */

            byte[] buffer = _frameEncoder.Encode(frame);

            _frameSender.Send(buffer);

            NetworkStats(buffer);

            Cv2.ImShow("Client Camera", frame);

            int key = Cv2.WaitKey(1) & 0xFF;
            if (key == 'q' || key == 'Q' || key == 27)
            {
                break;
            }
        }

        camera.Release();
        Cv2.DestroyAllWindows();
    }           
}