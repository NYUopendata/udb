using Infrastructure.Helper.Password.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Password
{
    public enum HashType
    {
        Default, // SHA256 will be used as the default
        SHA256,
        PBKDF2
    }

    public class PasswordGenerator : IPasswordGenerator
    {
        private const int SaltSize = 16; // 128 bit
        private const int KeySize = 20; // 160 bit
        private const int Iterations = 10000; // Number of iterations
        private readonly Dictionary<HashType, Func<string, string>> hashFunctions;
        private readonly Dictionary<HashType, Func<string, string, bool>> verifyFunctions;
        private const string encryptCharacters = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public PasswordGenerator()
        {
            hashFunctions = new Dictionary<HashType, Func<string, string>>()
            {
                { HashType.SHA256, EncryptPasswordSha256 },
                { HashType.PBKDF2, HashPasswordWithPBKDF2 }
            };

            verifyFunctions = new Dictionary<HashType, Func<string, string, bool>>()
            {
                { HashType.SHA256, (password, hashed) => hashed == EncryptPasswordSha256(password) },
                { HashType.PBKDF2, VerifyPasswordWithPBKDF2 }
            };
        }

        private string GetRandomPassword(int length)
        {
            char[] chars = encryptCharacters.ToCharArray();
            StringBuilder sb = new StringBuilder();

            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                byte[] data = new byte[4];
                for (int i = 0; i < length; i++)
                {
                    rng.GetBytes(data);
                    int value = BitConverter.ToInt32(data, 0) & int.MaxValue;
                    sb.Append(chars[value % chars.Length]);
                }
            }

            return sb.ToString();
        }

        public string AutoCreatePassword(int length = 8) => GetRandomPassword(length);

        public string HashPassword(string password, HashType hashType = HashType.Default)
        {
            if (hashType == HashType.Default)
                hashType = HashType.SHA256;

            return hashFunctions[hashType](password);
        }

        public bool VerifyPassword(string password, string hashedPassword, HashType hashType)
        {
            if (hashType == HashType.Default)
                hashType = HashType.SHA256;

            return verifyFunctions[hashType](password, hashedPassword);
        }

        public string EncryptPasswordSha256(string password)
        {
            using (SHA256 sha256 = new SHA256CryptoServiceProvider())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hash);
            }
        }

        private string HashPasswordWithPBKDF2(string password)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] salt = new byte[SaltSize];
                rng.GetBytes(salt);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
                {
                    byte[] key = pbkdf2.GetBytes(KeySize);
                    byte[] hashBytes = new byte[SaltSize + KeySize];
                    Array.Copy(salt, 0, hashBytes, 0, SaltSize);
                    Array.Copy(key, 0, hashBytes, SaltSize, KeySize);
                    return Convert.ToBase64String(hashBytes);
                }
            }
        }

        private bool VerifyPasswordWithPBKDF2(string password, string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);
            byte[] salt = new byte[SaltSize];
            Array.Copy(hashBytes, 0, salt, 0, SaltSize);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                byte[] key = pbkdf2.GetBytes(KeySize);
                for (int i = 0; i < KeySize; i++)
                {
                    if (hashBytes[i + SaltSize] != key[i])
                    {
                        return false;
                    }
                }
                return true;
            }
        }
    }
}