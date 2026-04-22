using OpenCvSharp;
using System.Net.Sockets;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Client.Services;
using Client;

// create logger
using var loggerFactory = LoggerFactory.Create(builder =>
{
   builder.AddSimpleConsole(options =>
   {
       options.SingleLine = true;
       options.TimestampFormat = "HH:mm:ss ";
   }).SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
});

ILogger<ClientPipeline> logger = loggerFactory.CreateLogger<ClientPipeline>();

// create client and stream
TcpClient client = new TcpClient();
logger.LogInformation("Connecting to server.");
client.Connect("127.0.0.1", 13000);
logger.LogInformation("Connected to server!");

NetworkStream stream = client.GetStream();
var tcpFrameSender = new TcpFrameSender(stream);

int jpegQuality = 95;
var jpegFrameEncoder = new JpegFrameEncoder(jpegQuality);

// feed encoder, sender and logger to pipeline
var pipeline = new ClientPipeline(jpegFrameEncoder, tcpFrameSender, logger);

pipeline.Run();







/* not required anymore as this has been delegated to JpegFrameEncoder
var encodeParams = new ImageEncodingParam[]
{
    new ImageEncodingParam(ImwriteFlags.JpegQuality, jpegQuality)
};
*/


// while (true)
// {
//     camera.Read(frame);

//     if (frame.Empty())
//     {
//         logger.LogWarning("Frame empty.");
//         continue;
//     }

//     /* not requred as this has been delegated to JpegFrameEncoder as well
//     Cv2.ImEncode(".jpg", frame, out byte[] buffer, encodeParams);
//     */

//     var jpegFrameEncoder = new JpegFrameEncoder(jpegQuality);
//     byte[] buffer = jpegFrameEncoder.Encode(frame);

//     var tcpFrameSender = new TcpFrameSender(stream);
//     // returns the frameLength byte[] so that we can use it for network stats below
//     byte[] frameLength = tcpFrameSender.Send(buffer);

//     /* delegated to TcpFrameSender
//     byte[] frameLength = BitConverter.GetBytes(buffer.Length);

//     stream.Write(frameLength, 0, frameLength.Length);
//     stream.Write(buffer, 0, buffer.Length);
//     */

//     framesSentInInterval++;
//     payloadBytesInterval += buffer.Length;
//     totalBytesInterval += buffer.Length + frameLength.Length;

//     if (statsTimer.Elapsed.TotalSeconds >= 1.0)
//     {
//         double elapsedSeconds = statsTimer.Elapsed.TotalSeconds;
//         double fps = framesSentInInterval / elapsedSeconds;
//         double frameSizeKB = framesSentInInterval > 0
//             ? (payloadBytesInterval / (double) framesSentInInterval) / 1024.0
//             : 0;
//         double bandwidthMbps = (totalBytesInterval * 8.0) / elapsedSeconds / 1_000_000.0;

//         logger.LogInformation(
//             "FPS: {Fps:F1} | Avg Frame Size: {FrameSizeKB:F1} KB | Bandwidth: {BandwidthMbps:F2} Mbps",
//             fps,
//             frameSizeKB,
//             bandwidthMbps
//         );

//         framesSentInInterval = 0;
//         payloadBytesInterval = 0;
//         totalBytesInterval = 0;
//         statsTimer.Restart();
//     }

//     int key = Cv2.WaitKey(1) & 0xFF;
//     if (key == 'q' || key == 'Q' || key == 27)
//     {
//         break;
//     }
// }

// camera.Release();
// Cv2.DestroyAllWindows();
