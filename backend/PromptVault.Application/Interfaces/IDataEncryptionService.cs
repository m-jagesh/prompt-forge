namespace PromptVault.Application.Interfaces;

/// <summary>
/// Service for encrypting and decrypting sensitive data using AES encryption
/// Used for storing sensitive configuration like SMTP passwords
/// </summary>
public interface IDataEncryptionService
{
    /// <summary>
    /// Encrypts plain text using AES encryption
    /// </summary>
    /// <param name="plainText">Text to encrypt</param>
    /// <returns>Base64-encoded encrypted text with IV prepended</returns>
    string Encrypt(string plainText);

    /// <summary>
    /// Decrypts encrypted text using AES encryption
    /// </summary>
    /// <param name="encryptedText">Base64-encoded encrypted text with IV prepended</param>
    /// <returns>Decrypted plain text</returns>
    string Decrypt(string encryptedText);
}
