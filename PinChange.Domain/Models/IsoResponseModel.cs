namespace PinChange.Domain.Models
{
    public class IsoResponseModel
    {
        public string MTI {  get; set; } = string.Empty;
        public Dictionary<int, string> Fields { get; set; } = new();
    }
}
