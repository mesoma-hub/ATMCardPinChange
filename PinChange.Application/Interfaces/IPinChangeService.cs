using PinChange.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PinChange.Application.Interfaces
{
    public interface IPinChangeService
    {
        Task<string> ChangePinAsync(string pan, string newPin);
    }
}
