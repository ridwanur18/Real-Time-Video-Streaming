using OpenCvSharp;

namespace Client.Interfaces;  

public interface IFrameEncoder
{
    byte[] Encode(Mat frame);
}