using System;
using System.Collections.Generic;
using System.Text;

namespace PinChange.Iso8583.Extensions
{
    public static class ByteExtensions
    {
        public static sbyte[] ToSByteArray(this byte[] bytes)
        {
            var result = new sbyte[bytes.Length];
            Buffer.BlockCopy(bytes, 0, result, 0, bytes.Length);
            return result;
        }

        public static byte[] ToByteArray(this sbyte[] sbytes)
        {
            var result = new byte[sbytes.Length];
            Buffer.BlockCopy(sbytes, 0, result, 0, sbytes.Length);
            return result;
        }
    }
}
