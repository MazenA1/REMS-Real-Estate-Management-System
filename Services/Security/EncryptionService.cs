using Interfaces;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Services.Security
{
    /// <summary>
    /// Provides encryption and decryption operations
    /// for sensitive application data.
    /// </summary>
    public class EncryptionService : IEncryptionService
    {
        private readonly byte[] _key;

        public EncryptionService(byte[] key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            if (key.Length != 32)
            {
                throw new ArgumentException(
                    "Encryption key must be 32 bytes.",
                    nameof(key));
            }

            _key = key;
        }

        public byte[] Encrypt(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
            {
                throw new ArgumentException(
                    "Plain text cannot be null or empty.",
                    nameof(plainText));
            }

            using (Aes aes = Aes.Create())
            {
                aes.Key = _key;

                aes.GenerateIV();

                byte[] plainBytes =
                    Encoding.UTF8.GetBytes(plainText);

                using (ICryptoTransform encryptor =
                    aes.CreateEncryptor())
                {
                    byte[] encryptedBytes =
                        encryptor.TransformFinalBlock(
                            plainBytes,
                            0,
                            plainBytes.Length);

                    byte[] result =
                        new byte[aes.IV.Length +
                                 encryptedBytes.Length];

                    Buffer.BlockCopy(
                        aes.IV,
                        0,
                        result,
                        0,
                        aes.IV.Length);

                    Buffer.BlockCopy(
                        encryptedBytes,
                        0,
                        result,
                        aes.IV.Length,
                        encryptedBytes.Length);

                    return result;
                }
            }
        }

        public string Decrypt(byte[] encryptedData)
        {
            if (encryptedData == null ||
                encryptedData.Length == 0)
            {
                throw new ArgumentException(
                    "Encrypted data cannot be null or empty.",
                    nameof(encryptedData));
            }

            using (Aes aes = Aes.Create())
            {
                aes.Key = _key;

                int ivLength =
                    aes.BlockSize / 8;

                if (encryptedData.Length <= ivLength)
                {
                    throw new ArgumentException(
                        "Encrypted data is invalid.",
                        nameof(encryptedData));
                }

                byte[] iv =
                    new byte[ivLength];

                byte[] cipherText =
                    new byte[
                        encryptedData.Length -
                        ivLength];

                Buffer.BlockCopy(
                    encryptedData,
                    0,
                    iv,
                    0,
                    ivLength);

                Buffer.BlockCopy(
                    encryptedData,
                    ivLength,
                    cipherText,
                    0,
                    cipherText.Length);

                aes.IV = iv;

                using (ICryptoTransform decryptor =
                    aes.CreateDecryptor())
                {
                    byte[] decryptedBytes =
                        decryptor.TransformFinalBlock(
                            cipherText,
                            0,
                            cipherText.Length);

                    return Encoding.UTF8.GetString(
                        decryptedBytes);
                }
            }
        }
    }
}