using Shared.Application.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Shared.Infrastructure.Services;

internal class StringHasher : IStringHasher
{
    public string Sha256Hash(string message)
    {
        using HashAlgorithm algorithm = SHA256.Create();
        var bytes = algorithm.ComputeHash(Encoding.UTF8.GetBytes(message));
        var sb = new StringBuilder();
        foreach (var b in bytes)
            sb.Append(b.ToString("X2"));
        return sb.ToString();
    }

    public string HmacSha256Hash(string message, string secretKey)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secretKey);
        var messageBytes = Encoding.UTF8.GetBytes(message);

        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(messageBytes);
        return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLower();
    }

    public string GenerateRandomInitializationVector()
    {
        using var aes = Aes.Create();
        aes.GenerateIV();
        var ivBytes = aes.IV;
        var ivHex = BitConverter.ToString(ivBytes).Replace("-", string.Empty);
        return ivHex;
    }

    public string Encrypt(string plainText, string encryptionKey, string iv)
    {
        var keyBytes = Encoding.UTF8.GetBytes(encryptionKey);
        var ivBytes = StringToByteArray(iv);
        using var aes = Aes.Create();
        aes.Key = keyBytes;
        aes.IV = ivBytes;

        var transform = aes.CreateEncryptor(aes.Key, aes.IV);
        using var memoryStream = new MemoryStream();
        using var cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        cryptoStream.Write(plainBytes, 0, plainBytes.Length);
        cryptoStream.FlushFinalBlock();
        var encryptedBytes = memoryStream.ToArray();
        return BitConverter.ToString(encryptedBytes).Replace("-", string.Empty);
    }

    public string Decrypt(string encryptedText, string encryptionKey, string iv)
    {
        var keyBytes = Encoding.UTF8.GetBytes(encryptionKey);
        var ivBytes = StringToByteArray(iv);
        using var aes = Aes.Create();
        aes.Key = keyBytes;
        aes.IV = ivBytes;

        var transform = aes.CreateDecryptor(aes.Key, aes.IV);
        using var memoryStream = new MemoryStream();
        using var cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
        var encryptedBytes = StringToByteArray(encryptedText);
        cryptoStream.Write(encryptedBytes, 0, encryptedBytes.Length);
        cryptoStream.FlushFinalBlock();
        var plainBytes = memoryStream.ToArray();
        return Encoding.UTF8.GetString(plainBytes);
    }

    public bool TryDecrypt(string encryptedText, string encryptionKey, string iv, out string decryptedText)
    {
        try
        {
            decryptedText = Decrypt(encryptedText, encryptionKey, iv);
            return true;
        }
        catch
        {
            decryptedText = default;
            return false;
        }
    }

    private static byte[] StringToByteArray(string hex)
    {
        var numberChars = hex.Length;
        var bytes = new byte[numberChars / 2];
        for (var i = 0; i < numberChars; i += 2)
        {
            bytes[i / 2] = Convert.ToByte(hex.Substring(i, 2), 16);
        }
        return bytes;
    }
}
