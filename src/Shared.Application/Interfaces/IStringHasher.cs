namespace Shared.Application.Interfaces;

public interface IStringHasher
{
    string Sha256Hash(string text);
    string HmacSha256Hash(string message, string secretKey);
    string GenerateRandomInitializationVector();
    string Encrypt(string plainText, string encryptionKey, string iv);
    string Decrypt(string encryptedText, string encryptionKey, string iv);
    bool TryDecrypt(string encryptedText, string encryptionKey, string iv, out string decryptedText);
}
