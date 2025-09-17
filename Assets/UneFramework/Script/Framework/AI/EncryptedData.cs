using UnityEngine;
using System.Security.Cryptography;
using System.Text;
using System;

[CreateAssetMenu(fileName = "EncryptedData", menuName = "Security/Encrypted Data")]
public class EncryptedData : ScriptableObject
{
    [SerializeField, TextArea] private string _encryptedValue;
    [SerializeField] private string _encryptionKey = "base-DisplayName"; // 这只是示例，实际应使用更安全的密钥管理

    public string GetDecryptedValue()
    {
        try
        {
            byte[] buffer = Convert.FromBase64String(_encryptedValue);
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(_encryptionKey.PadRight(32));
                aes.IV = new byte[16]; // 实际项目中应使用随机IV
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                byte[] decrypted = decryptor.TransformFinalBlock(buffer, 0, buffer.Length);
                return Encoding.UTF8.GetString(decrypted);
            }
        }
        catch
        {
            Debug.LogError("Decryption failed");
            return string.Empty;
        }
    }

    public void SetEncryptedValue(string plainText)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(plainText);
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(_encryptionKey.PadRight(32));
            aes.IV = new byte[16];
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            byte[] encrypted = encryptor.TransformFinalBlock(buffer, 0, buffer.Length);
            _encryptedValue = Convert.ToBase64String(encrypted);
        }
    }
}