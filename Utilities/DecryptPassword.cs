using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;

namespace TestAD_CSharp_Selenium_Spec_Flow.Utilities
{
    class DecryptPassword
    {
        // Simply used to not store the password in plain text
        public string DecryptThePassword()
        {
            string password = File.ReadAllText(Path.Combine(Environment.CurrentDirectory, "Configurations\\password.secure"));
            string EncryptionKey = "2,21,22,23,19,87,2,21,22,23,19,87,2,21,22,23,19,87,2,21,22,23,19,87";
            byte[] cipherBytes = Convert.FromBase64String(password);
            using (Aes encryptor = Aes.Create())
            {
                Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                encryptor.Key = pdb.GetBytes(32);
                encryptor.IV = pdb.GetBytes(16);
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(cipherBytes, 0, cipherBytes.Length);
                        cs.Close();
                    }
                    password = Encoding.Unicode.GetString(ms.ToArray());
                }
            }
            return password;
        }
    }
}

