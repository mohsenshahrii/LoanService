using System.Security.Cryptography;
using System.Text;


namespace LoanServiceAPI.Services
{
    public class EncryptionService : IEncryptionService
    {
        // Simple symmetric encryption for demo ONLY. Replace with proper data protection.
        private readonly byte[] _key = new byte[32];
        public EncryptionService() { using var rng = RandomNumberGenerator.Create(); rng.GetBytes(_key); }


        public string Protect(string plain)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.GenerateIV();
            using var ms = new MemoryStream();
            ms.Write(aes.IV, 0, aes.IV.Length);
            using var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write);
            var bytes = Encoding.UTF8.GetBytes(plain);
            cs.Write(bytes, 0, bytes.Length);
            cs.FlushFinalBlock();
            return Convert.ToBase64String(ms.ToArray());
        }


        public string Unprotect(string cipher)
        {
            var all = Convert.FromBase64String(cipher);
            using var aes = Aes.Create();
            aes.Key = _key;
            var iv = new byte[aes.BlockSize / 8];
            Array.Copy(all, 0, iv, 0, iv.Length);
            aes.IV = iv;
            using var ms = new MemoryStream(all, iv.Length, all.Length - iv.Length);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var sr = new StreamReader(cs, Encoding.UTF8);
            return sr.ReadToEnd();
        }
    }
}