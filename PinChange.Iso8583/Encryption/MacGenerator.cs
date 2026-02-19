using System.Security.Cryptography;

namespace PinChange.Iso8583.Encryption
{
    public class MacGenerator
    {
        private readonly byte[] _macKey = Convert.FromHexString("11223344556677881122334455667788");

        public byte[] GenerateMac(byte[] isoMessage)
        {
            var padded = PadToBlockSize(isoMessage, 8);

            var blocks = SplitIntoBlocks(padded, 8);

            byte[] iv = new byte[8];
            byte[] result = iv;

            foreach(var block in blocks)
            {
                var xor = Xor(result, block);
                result = TripleDesEncrypt(xor, _macKey);
            }
            return result.Take(8).ToArray();
        }

        private byte[] PadToBlockSize(byte[] data, int blockSize)
        {
            int padding = blockSize - (data.Length % blockSize);
            return data.Concat(new byte[padding]).ToArray();
        }

        private List<byte[]> SplitIntoBlocks(byte[] data, int size)
        {
            var blocks = new List<byte[]>();
            for(int i = 0; i < data.Length; i += size)
            {
                blocks.Add(data.Skip(i).Take(size).ToArray());
            }
            return blocks;
        }

        private byte[] Xor(byte[] a, byte[] b)
        {
            var result = new byte[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                result[i] = (byte)(a[i] ^ b[i]);
            }
            return result;
        }

        private byte[] TripleDesEncrypt(byte[] data, byte[] macKey)
        {
            using var tdes = TripleDES.Create();
            tdes.Mode = CipherMode.ECB;
            tdes.Padding = PaddingMode.None;
            tdes.Key = macKey;

            using var encryptor = tdes.CreateEncryptor();
            return encryptor.TransformFinalBlock(data, 0, data.Length);
        }
    }
}
