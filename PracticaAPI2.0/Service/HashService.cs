using System.Security.Cryptography;

namespace PracticaAPI2._0.Service
{
    

    public class HashService
    {
        public string ComputeHash(Stream stream)
        {
            using var sha = SHA256.Create();
            var hash = sha.ComputeHash(stream);
            stream.Position = 0;
            return Convert.ToHexString(hash);
        }
    }

}
