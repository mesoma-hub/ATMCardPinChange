using NetCore8583;
using System.Text;

namespace PinChange.Iso8583.Factory
{
    public static class IsoClientFactory
    {
        public static MessageFactory<IsoMessage> Create()
        {
            var factory = new MessageFactory<IsoMessage>();
            factory.UseBinaryMessages = false;
            factory.Encoding = Encoding.ASCII;
            factory.AssignDate = true;
            return factory;
        }
    }
}
