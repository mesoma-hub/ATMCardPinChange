using NetCore8583;
using PinChange.Iso8583.Extensions;
using PinChange.Iso8583.Factory;

namespace PinChange.Iso8583.Parsers
{
    public class IsoResponseParser
    {
        private readonly MessageFactory<IsoMessage> _factory;
        private const string PATH = @"../../../../PinChange.Iso8583/ISO8583Config.xml";

        public IsoResponseParser()
        {
            Path.GetFullPath("ISO8583Config.xml");
            string configPath = PATH;
            //if (!File.Exists(configPath)) throw new FileNotFoundException($"Config file not found at {configPath}");
            _factory = IsoClientFactory.Create();
            _factory.SetConfigPath(configPath);
        }

        public IsoMessage Parse(byte[] responseBytes)
        {
            var signedBytes = responseBytes.ToSByteArray();
            return _factory.ParseMessage(signedBytes, 0);            
        }

        public string GetResponseCode(IsoMessage message)
        {
            return message.GetField(39)?.Value?.ToString() ?? "??";
        }

    }
}
