using Konscious.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Cryptie.Helpers
{
    internal static class CryptoHelper
    {
        private const int KeySize = 32; // 256-bit
        private const int IvSize = 16;  // 128-bit
        private const int SaltSize = 16;
        private const int Iterations = 100000;

        public static string Encrypt(string plainText, string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            using var keyDerivation = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = keyDerivation.GetBytes(KeySize);

            // --- First layer (AES) ---
            using var aes = Aes.Create();
            aes.Key = key;
            aes.GenerateIV();

            byte[] firstLayer;

            using (var ms = new MemoryStream())
            {
                using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                using (var sw = new StreamWriter(cs))
                {
                    sw.Write(plainText);
                }
                firstLayer = ms.ToArray();
            }

            // --- Second layer (AES-GCM) ---
            byte[] nonce = RandomNumberGenerator.GetBytes(12);
            byte[] ciphertext = new byte[firstLayer.Length];
            byte[] tag = new byte[16];

            using var aesGcm = new AesGcm(key);
            aesGcm.Encrypt(nonce, firstLayer, ciphertext, tag);

            // Combine everything
            using var final = new MemoryStream();
            final.Write(salt);
            final.Write(aes.IV);
            final.Write(nonce);
            final.Write(tag);
            final.Write(ciphertext);

            return Convert.ToBase64String(final.ToArray());
        }

        public static string Decrypt(string cipherText, string password)
        {
            byte[] full = Convert.FromBase64String(cipherText);

            int offset = 0;

            byte[] salt = full[offset..(offset += SaltSize)];
            byte[] iv = full[offset..(offset += IvSize)];
            byte[] nonce = full[offset..(offset += 12)];
            byte[] tag = full[offset..(offset += 16)];
            byte[] ciphertext = full[offset..];

            using var keyDerivation = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            byte[] key = keyDerivation.GetBytes(KeySize);

            // --- Remove second layer (AES-GCM) ---
            byte[] firstLayer = new byte[ciphertext.Length];

            using (var aesGcm = new AesGcm(key))
            {
                aesGcm.Decrypt(nonce, ciphertext, tag, firstLayer);
            }

            // --- Remove first layer (AES) ---
            using var aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;

            using var ms = new MemoryStream(firstLayer);
            using var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }

        public static byte[] HashPassword(string password, byte[] salt)
        {
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
            {
                Salt = salt,
                DegreeOfParallelism = 8, // CPU cores
                Iterations = 4,          // time cost
                MemorySize = 1024 * 64   // 64 MB
            };

            return argon2.GetBytes(32); // 256-bit hash
        }
        public static byte[] GenerateSalt(int size = 16)
        {
            var salt = new byte[size];
            RandomNumberGenerator.Fill(salt);
            return salt;
        }
    }
}
