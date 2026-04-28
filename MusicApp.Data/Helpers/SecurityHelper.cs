using System;
using System.Security.Cryptography;
using System.Text;

namespace MusicApp.Data
{
    public static class SecurityHelper
    {
        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + "MusicAppSalt_2024"));
            return Convert.ToBase64String(bytes);
        }

        public static bool VerifyPassword(string password, string hash)
            => HashPassword(password) == hash;
    }
}