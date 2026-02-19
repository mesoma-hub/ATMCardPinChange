using System;
using System.Collections.Generic;
using System.Text;

namespace PinChange.Domain.Models
{
    public class IsoRequest
    {
        public string MTI { get; set; } = string.Empty;
        // fields are stored as 2 -> PAN, 3 -> Processing Code, 52 -> PIN Block
        public Dictionary<int, string> Fields { get; set; } = new();
    }
}
