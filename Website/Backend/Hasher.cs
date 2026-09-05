using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Webserver.Backend
{
    public class Hasher
    {
        // idk how to do with those salts yet, nor sure if its worth it
        public string HashPass(string pass)
        {
            return BCrypt.Net.BCrypt.EnhancedHashPassword(pass, 13);
        }

        public bool ValidatePass(string pass, string dbpass)
        {
            return BCrypt.Net.BCrypt.EnhancedVerify(pass, dbpass);
        }

        public static string GenerateUrlSafeCode(int byteLength = 32)
        {
            Span<byte> buffer = stackalloc byte[byteLength];
            RandomNumberGenerator.Fill(buffer);
            return Convert.ToBase64String(buffer)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }
    }
}
