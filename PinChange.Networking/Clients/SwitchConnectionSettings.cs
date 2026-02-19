namespace PinChange.Networking.Clients
{
    public class SwitchConnectionSettings
    {
        public string IpAddress { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 5000;
        public int TimeOutMs { get; set; } = 15000;
    }
}
