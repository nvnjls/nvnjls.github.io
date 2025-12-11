using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements.Experimental;

namespace Utils.FileIO
{

    public static class Cipher
    {

        public static string GenerateBase64Key()
        {
            byte[] key = new byte[32]; // 256 bits for AES-256
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(key);
            }
            string keyBase64 = Convert.ToBase64String(key);
            return keyBase64;
        }

        /// <summary>
        /// Encrypts a JSON string using AES with the provided key.
        /// </summary>
        /// <param name="str">The JSON string to encrypt.</param>
        /// <param name="key">The encryption key (128, 192, or 256 bits).</param>
        /// <returns>A byte array containing the IV and the encrypted data.</returns>
        public static byte[] Encrypt(string str, string base64Key, byte[] iv = null)
        {
            if (string.IsNullOrWhiteSpace(str))
                throw new ArgumentException("JSON data cannot be null, empty, or whitespace.", nameof(str));

            if (string.IsNullOrWhiteSpace(base64Key))
                throw new ArgumentException("Key cannot be null, empty, or whitespace.", nameof(base64Key));

            byte[] key = Convert.FromBase64String(base64Key);

            if (key == null || (key.Length != 16 && key.Length != 24 && key.Length != 32))
                throw new ArgumentException("Key must be 128, 192, or 256 bits long.", nameof(base64Key));

            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    if (iv == null)
                    {
                        aes.GenerateIV(); // Generate a unique IV for this encryption session
                        iv = aes.IV;
                    }

                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        // Write the IV to the start of the memory stream
                        memoryStream.Write(iv, 0, iv.Length);

                        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        using (StreamWriter writer = new StreamWriter(cryptoStream))
                        {
                            writer.Write(str);
                        }

                        // Return the combined IV + ciphertext as a byte array
                        return memoryStream.ToArray();
                    }
                }
            }
            catch (CryptographicException ex)
            {
                Debug.LogError($"Encryption failed due to a cryptographic error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Encryption failed due to an unexpected error: {ex.Message}");
                return null;
            }
        }


        /// <summary>
        /// Decrypts an encrypted JSON byte array using AES with the provided key.
        /// </summary>
        /// <param name="encryptedData">The encrypted byte array (IV + ciphertext).</param>
        /// <param name="key">The decryption key (128, 192, or 256 bits).</param>
        /// <returns>The decrypted JSON string.</returns>
        public static string Decrypt(byte[] encryptedData, string base64Key)
        {
            if (string.IsNullOrWhiteSpace(base64Key))
                throw new ArgumentException("Key cannot be null, empty, or whitespace.", nameof(base64Key));

            byte[] key = Convert.FromBase64String(base64Key);

            if (key == null || (key.Length != 16 && key.Length != 24 && key.Length != 32))
                throw new ArgumentException("Key must be 128, 192, or 256 bits long.", nameof(base64Key));

            if (encryptedData == null || encryptedData.Length < 16)
                throw new ArgumentException("Encrypted data is invalid or too short.", nameof(encryptedData));

            try
            {
                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;

                    // Extract the IV from the start of the encrypted data
                    byte[] iv = new byte[16]; // AES block size is 16 bytes
                    Array.Copy(encryptedData, 0, iv, 0, iv.Length);
                    aes.IV = iv;

                    // Extract the ciphertext (everything after the IV)
                    byte[] ciphertext = new byte[encryptedData.Length - iv.Length];
                    Array.Copy(encryptedData, iv.Length, ciphertext, 0, ciphertext.Length);

                    // Decrypt the ciphertext
                    using (MemoryStream memoryStream = new MemoryStream(ciphertext))
                    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (StreamReader reader = new StreamReader(cryptoStream))
                    {
                        // Read and return the decrypted JSON string
                        return reader.ReadToEnd();
                    }
                }
            }
            catch (CryptographicException ex)
            {
                // Specific handling for decryption failures
                Debug.LogError($"Decryption failed due to a cryptographic error: {ex.Message}");
                return null;
            }
            catch (IOException ex)
            {
                // Specific handling for IO issues (unlikely here but for completeness)
                Debug.LogError($"Decryption failed due to an IO error: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                // General exception handling
                Debug.LogError($"Decryption failed due to an unexpected error: {ex.Message}");
                return null;
            }
        }

    }
}
