using System.Security.Cryptography;
using System.Text;

namespace TASK_4.Services
{
    public class FairPlayService
    {
        public byte[] GenerateSecretKey()
        {
            return RandomNumberGenerator.GetBytes(32);
        }

        public string GeneratorHmac(byte[] secretKey, string data)
        {
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);

            using var hmac = new HMACSHA256(secretKey);

            byte[] hashBytes = hmac.ComputeHash(dataBytes);

            return Convert.ToHexString(hashBytes);

        }

        public bool VerifyHmac(byte[] secretKey, string data, string originalHmac)
        {
            string newHmac = GeneratorHmac(secretKey, data);

            return CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(newHmac),
                Convert.FromHexString(originalHmac)
            );
        }


    }
}
