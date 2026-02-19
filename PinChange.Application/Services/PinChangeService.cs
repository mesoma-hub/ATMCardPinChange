using PinChange.Application.Interfaces;
using PinChange.Iso8583.Builders;
using PinChange.Iso8583.Parsers;
using PinChange.Networking.Clients;

namespace PinChange.Application.Services
{
    public class PinChangeService : IPinChangeService
    {
        private readonly IsoTcpClient _isoTcpClient;
        private readonly IsoResponseParser _isoParser;
        private readonly PinChangeMessageBuilder _builder;

        public PinChangeService(IsoTcpClient isoTcpClient, PinChangeMessageBuilder isoBuilder, IsoResponseParser isoParser)
        {
            _isoTcpClient = isoTcpClient;
            _builder = isoBuilder;
            _isoParser = isoParser;
        }

        public async Task<string> ChangePinAsync(string pan, string newPin)
        {
            // Build ISO Message
            var isoBytes = _builder.Build(pan, newPin, "TERMID01");
            
            // Send RAW bytes over TCP
            await _isoTcpClient.SendAsync(isoBytes);

            // Receive RAW bytes
            var responseBytes = await _isoTcpClient.ReceiveAsync();

            // Parse into IsoMessage
            var isoResponse = _isoParser.Parse(responseBytes);

            var responseCode = _isoParser.GetResponseCode(isoResponse);

            return TranslateResponse(responseCode);
        }

        private string TranslateResponse(string code)
        {
            return code switch
            {
                "00" => "PIN Successfully changed",
                "55" => "Incorrect PIN",
                "51" => "Insufficient funds",
                "91" => "Issuer or switch inoperative",
                _ => $"Unknown response from switch: {code}"
            };
        }
    }
}
