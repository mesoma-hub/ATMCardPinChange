

namespace PinChange.Domain.Models
{
    public class PinChangeRequest
    {
        public string Pan {  get; set; } = string.Empty;
        public string NewPin { get; set; } = String.Empty;
    }
}
