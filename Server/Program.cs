using Server;
using Microsoft.Extensions.Logging;


using var loggerFactory = LoggerFactory.Create(builder =>
{
   builder.AddSimpleConsole(options =>
   {
       options.SingleLine = true;
       options.TimestampFormat = "HH:mm:ss ";
   }).SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
});

ILogger<TcpFrameServer> logger = loggerFactory.CreateLogger<TcpFrameServer>();

TcpFrameServer server = new TcpFrameServer(logger);
server.StartServer();