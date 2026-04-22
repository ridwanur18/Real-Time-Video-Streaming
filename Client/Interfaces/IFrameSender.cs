namespace Client.Interfaces;

public interface IFrameSender
{
    byte[] Send(byte[] payload);
}