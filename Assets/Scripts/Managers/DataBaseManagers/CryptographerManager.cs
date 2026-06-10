using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class CryptoManager
{
    // A chave precisa ter EXATAMENTE 32 caracteres (256 bits).
    // O Vetor de Inicialização (IV) precisa ter EXATAMENTE 16 caracteres (128 bits).
    // ATENÇÃO: Se você perder ou alterar essa chave no futuro, todos os dados salvos ficarão ilegíveis para sempre!
    private static readonly string encryptionKey = "KKopterKeyCrypto2395609217804103"; 
    private static readonly string encryptionIV = "k8Kryc872136543a";

    public static string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;

        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = Encoding.UTF8.GetBytes(encryptionKey);
            aesAlg.IV = Encoding.UTF8.GetBytes(encryptionIV);

            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                {
                    swEncrypt.Write(plainText);
                }
                return Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    public static string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText)) return cipherText;

        try
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Encoding.UTF8.GetBytes(encryptionKey);
                aesAlg.IV = Encoding.UTF8.GetBytes(encryptionIV);

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                using (MemoryStream msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText)))
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogWarning($"Erro ao descriptografar dado: {e.Message}");
            return "Dado Protegido/Corrompido";
        }
    }
}