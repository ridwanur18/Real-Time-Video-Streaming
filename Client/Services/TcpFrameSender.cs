using System.Net.Sockets;
using Client.Interfaces;

namespace Client.Services;

public class TcpFrameSender : IFrameSender
{   
    private readonly NetworkStream _stream;

    public TcpFrameSender(NetworkStream stream)
    {
        _stream = stream;
    }

    public byte[] Send(byte[] payload)
    {
        byte[] frameLength = BitConverter.GetBytes(payload.Length);

        _stream.Write(frameLength, 0, frameLength.Length);
        _stream.Write(payload, 0, payload.Length);

        return frameLength;
    }
}