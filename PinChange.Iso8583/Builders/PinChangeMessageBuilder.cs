using NetCore8583;
using PinChange.Iso8583.Extensions;
using System.Text;

namespace PinChange.Iso8583.Builders
{
    public class PinChangeMessageBuilder
    {
        private readonly MessageFactory<IsoMessage> _factory;

        public PinChangeMessageBuilder(MessageFactory<IsoMessage> factory)
        {
            _factory = factory;
        }

        public byte[] Build(string pan, string newPin, string terminalId) 
        {
            // 02
            var iso = _factory.NewMessage(0x0200);

            // Field 2 - PAN 
            iso.SetField(2, new IsoValue(IsoType.LLVAR, pan, pan.Length));

            // Field 3 - Processing code (PIN Tochange)
            iso.SetField(3, new IsoValue(IsoType.NUMERIC, "990000", 6));

            // Field 7 - Time
            iso.SetField(7, new IsoValue(IsoType.DATE10, GetTransmissionDateTime(), 10));

            // Field 11 - STAN
            iso.SetField(11, new IsoValue(IsoType.NUMERIC, new Random().Next(0, 999999).ToString("D6"), 6));

            // Field 41 - Terminal ID
            iso.SetField(41, new IsoValue(IsoType.ALPHA, terminalId, 8));

            // Field 52 - PIN Block (for now plain, encryption later)
            iso.SetField(52, new IsoValue(IsoType.BINARY, Encoding.ASCII.GetBytes(newPin), 8));

            // Convert ISO -> sbyte[] -> byte[]
            return iso.WriteData().ToByteArray();
        }

        private string GetTransmissionDateTime()
        {
            return DateTime.UtcNow.ToString("MMddHHmmss");
        }
    }
}
