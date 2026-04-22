using Client.Interfaces;
using OpenCvSharp;

namespace Client.Services;

public class JpegFrameEncoder : IFrameEncoder
{   
    private int _jpegQuality;
    private ImageEncodingParam[] _imageEncodingParams;
    
    public JpegFrameEncoder(int jpegQuality)
    {
        _jpegQuality = jpegQuality;
        _imageEncodingParams = new ImageEncodingParam[]
        {
            new ImageEncodingParam(ImwriteFlags.JpegQuality, _jpegQuality)
        };
    }

    public byte[] Encode(Mat frame)
    {
        Cv2.ImEncode(".jpg", frame, out byte[] buffer, _imageEncodingParams);

        return buffer;
    }
}