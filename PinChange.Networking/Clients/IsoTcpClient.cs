using System.Net.Sockets;

namespace PinChange.Networking.Clients
{
    public class IsoTcpClient
    {
        private readonly SwitchConnectionSettings _settings;
        private NetworkStream _stream;
        private readonly TcpClient _tcpClient;
        public IsoTcpClient(SwitchConnectionSettings settings)
        {
            _settings = settings;
            _tcpClient = new TcpClient();
        }

        private async Task ConnectAsync()
        {
            await _tcpClient.ConnectAsync(_settings.IpAddress, _settings.Port);
            _stream = _tcpClient.GetStream();
        }
        public async Task SendAsync(byte[] isoMessage)
        {
            await ConnectAsync();
            
            // Add 2-byte length header 
            ushort length = (ushort)isoMessage.Length;
            var header = BitConverter.GetBytes(length);

            if(BitConverter.IsLittleEndian) Array.Reverse(header);
                        
            // Send
            await _stream.WriteAsync(header);
            await _stream.WriteAsync(isoMessage);
            await _stream.FlushAsync();            
        }

        public async Task<byte[]> ReceiveAsync()
        {
            // Read Length
            var lengthBytes = await ReceiveExactAsync(2);
            if (BitConverter.IsLittleEndian) Array.Reverse(lengthBytes);

            var length = BitConverter.ToUInt16(lengthBytes, 0);

            // Read ISO bytes
            return await ReceiveExactAsync(length);
        }

        private async Task<byte[]> ReceiveExactAsync(int length)
        {
            var buffer = new byte[length];
            int totalRead = 0;

            while (totalRead < length)
            {
                int read = await _stream.ReadAsync(buffer, totalRead, length - totalRead);
                if (read == 0) throw new Exception("Connection closed");
                totalRead += read;
            }
            return buffer;
        }
    }
}
