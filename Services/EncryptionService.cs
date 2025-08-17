using System.Security.Cryptography;

namespace SecureFileTransfer.Services
{
    public interface IEncryptionService
    {
        Task<(byte[] EncryptedData, string Key, string IV)> EncryptFileAsync(byte[] fileData);
        Task<byte[]> DecryptFileAsync(byte[] encryptedData, string key, string iv);
    }

    public class EncryptionService : IEncryptionService
    {
        private readonly ILogger<EncryptionService> _logger;

        public EncryptionService(ILogger<EncryptionService> logger)
        {
            _logger = logger;
        }

        public async Task<(byte[] EncryptedData, string Key, string IV)> EncryptFileAsync(byte[] fileData)
        {
            try
            {
                using Aes aes = Aes.Create();
                aes.KeySize = 256; // AES-256
                aes.GenerateKey();
                aes.GenerateIV();

                // Convert key and IV to Base64 strings for storage
                string keyBase64 = Convert.ToBase64String(aes.Key);
                string ivBase64 = Convert.ToBase64String(aes.IV);

                // Create encryptor
                using ICryptoTransform encryptor = aes.CreateEncryptor();

                // Encrypt the data
                using MemoryStream msEncrypt = new MemoryStream();
                using CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);

                await csEncrypt.WriteAsync(fileData, 0, fileData.Length);
                await csEncrypt.FlushFinalBlockAsync();

                return (msEncrypt.ToArray(), keyBase64, ivBase64);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error encrypting file");
                throw new ApplicationException("File encryption failed", ex);
            }
        }

        public async Task<byte[]> DecryptFileAsync(byte[] encryptedData, string keyBase64, string ivBase64)
        {
            try
            {
                using Aes aes = Aes.Create();
                aes.KeySize = 256; // AES-256

                // Convert Base64 strings back to byte arrays
                aes.Key = Convert.FromBase64String(keyBase64);
                aes.IV = Convert.FromBase64String(ivBase64);

                // Create decryptor
                using ICryptoTransform decryptor = aes.CreateDecryptor();

                // Decrypt the data
                using MemoryStream msDecrypt = new MemoryStream(encryptedData);
                using CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
                using MemoryStream resultStream = new MemoryStream();

                await csDecrypt.CopyToAsync(resultStream);
                return resultStream.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting file");
                throw new ApplicationException("File decryption failed", ex);
            }
        }
    }
}