using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SupplierPortal.Core.Abstractions
{
    public class EncryptorService
    {
        // Encripta un string con una passphrase
        public static string Encrypt(string plainText, string passphrase)
        {
            using (Aes aes = Aes.Create())
            {
                // Genera una sal aleatoria de 16 bytes
                byte[] salt = GenerateSalt(16);

                // Deriva la clave y el IV a partir de la passphrase y la sal
                using (var keyDerivation = new Rfc2898DeriveBytes(passphrase, salt, 10000))
                {
                    aes.Key = keyDerivation.GetBytes(aes.KeySize / 8);
                    aes.IV = keyDerivation.GetBytes(aes.BlockSize / 8);
                }

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Escribe la sal al inicio del stream
                    memoryStream.Write(salt, 0, salt.Length);

                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
                        cryptoStream.FlushFinalBlock();

                        // Devuelve el texto cifrado en formato Base64
                        return Convert.ToBase64String(memoryStream.ToArray());
                    }
                }
            }
        }

        // Desencripta un string con una passphrase
        public static string Decrypt(string cipherText, string passphrase)
        {
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                // Extrae la sal del texto cifrado (los primeros 16 bytes)
                byte[] salt = new byte[16];
                Array.Copy(cipherBytes, 0, salt, 0, salt.Length);

                // Deriva la clave y el IV a partir de la passphrase y la sal
                using (var keyDerivation = new Rfc2898DeriveBytes(passphrase, salt, 10000))
                {
                    aes.Key = keyDerivation.GetBytes(aes.KeySize / 8);
                    aes.IV = keyDerivation.GetBytes(aes.BlockSize / 8);
                }

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    // Desencripta el texto cifrado (después de la sal)
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(cipherBytes, salt.Length, cipherBytes.Length - salt.Length);
                        cryptoStream.FlushFinalBlock();

                        // Devuelve el texto descifrado
                        return Encoding.UTF8.GetString(memoryStream.ToArray());
                    }
                }
            }
        }

        // Genera una sal aleatoria
        private static byte[] GenerateSalt(int size)
        {
            byte[] salt = new byte[size];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }
    }
}
