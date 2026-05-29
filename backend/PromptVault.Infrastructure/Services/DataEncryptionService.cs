using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using PromptVault.Application.Interfaces;

namespace PromptVault.Infrastructure.Services;

/// <summary>
/// AES encryption service for sensitive data
/// Uses 256-bit AES encryption with randomly generated IV for each encryption
/// </summary>
public class DataEncryptionService : IDataEncryptionService
{
    private readonly byte[] _key;

    public DataEncryptionService(IConfiguration configuration)
    {
        // Get encryption key from configuration
        var keyString = configuration["Encryption:Key"]
            ?? throw new InvalidOperationException(
                "Encryption key not configured. Please set 'Encryption:Key' in appsettings.json or environment variables.");

        try
        {
            _key = Convert.FromBase64String(keyString);

            if (_key.Length != 32) // 256 bits
            {
                throw new InvalidOperationException(
                    "Encryption key must be 256 bits (32 bytes). Generate using: Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))");
            }
        }
        catch (FormatException)
        {
            throw new InvalidOperationException(
                "Encryption key must be a valid Base64 string. Generate using: Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))");
        }
    }

    /// <summary>
    /// Encrypts plain text using AES-256 encryption
    /// IV is randomly generated for each encryption and prepended to the ciphertext
    /// </summary>
    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            throw new ArgumentException("Plain text cannot be null or empty", nameof(plainText));

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.Mode = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;
        aes.GenerateIV(); // Generate random IV for this encryption

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var msEncrypt = new MemoryStream();

        // Prepend IV to the encrypted data
        msEncrypt.Write(aes.IV, 0, aes.IV.Length);

        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
        using (var swEncrypt = new StreamWriter(csEncrypt, Encoding.UTF8))
        {
            swEncrypt.Write(plainText);
        }

        return Convert.ToBase64String(msEncrypt.ToArray());
    }

    /// <summary>
    /// Decrypts encrypted text using AES-256 encryption
    /// Extracts IV from the beginning of the ciphertext
    /// </summary>
    public string Decrypt(string encryptedText)
    {
        if (string.IsNullOrEmpty(encryptedText))
            throw new ArgumentException("Encrypted text cannot be null or empty", nameof(encryptedText));

        try
        {
            var fullCipher = Convert.FromBase64String(encryptedText);

            using var aes = Aes.Create();
            aes.Key = _key;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            // Extract IV from the beginning of the encrypted data
            var iv = new byte[aes.IV.Length];
            var cipher = new byte[fullCipher.Length - iv.Length];

            Array.Copy(fullCipher, iv, iv.Length);
            Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);
            aes.IV = iv;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var msDecrypt = new MemoryStream(cipher);
            using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
            using var srDecrypt = new StreamReader(csDecrypt, Encoding.UTF8);

            return srDecrypt.ReadToEnd();
        }
        catch (CryptographicException ex)
        {
            throw new InvalidOperationException("Failed to decrypt data. The encryption key may be incorrect.", ex);
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("Invalid encrypted text format.", ex);
        }
    }
}
