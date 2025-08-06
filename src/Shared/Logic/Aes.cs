using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;

namespace ckEditor2.Shared.Logic
{
    public static class AesProcesing
    {
        public static async Task<Dictionary<string, byte[]>> EncryptAsync(
            this Dictionary<string, byte[]>? val,
            ApiClient? apiClient)
        {
            var res = new Dictionary<string, byte[]>();

            HttpResponseMessage response = await apiClient.PrivateEncrypt(val);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<Dictionary<string, byte[]>>();

                foreach (var item in result)
                {
                    res.Add($"{item.Key}", item.Value);
                }
            }

            return res;
        }
        public static string md5(byte[] val)
        {
            byte[] hash = ((HashAlgorithm)CryptoConfig.CreateFromName("MD5")).ComputeHash(val);

            string encoded = BitConverter.ToString(hash)
               .Replace("-", string.Empty)
               .ToLower();

            return encoded;
        }
        public static byte[] EncryptStringToBytes_Aes(
            byte[] plainText,
            byte[] Key,
            byte[] IV)
        {
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");
            byte[] encrypted;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.KeySize = 128;
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                //aesAlg.Padding = PaddingMode.Zeros;

                //var toEncrB = Encoding.UTF8.GetBytes(plainText);
                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
                //var toEncrFinalBlock = encryptor.TransformFinalBlock(toEncrB, 0, toEncrB.Length);
                //var toEncrS = Encoding.UTF8.GetString(toEncrFinalBlock);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            //swEncrypt.Write(plainText);
                            swEncrypt.BaseStream.Write(plainText, 0, plainText.Length);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }

        public static byte[] DecryptStringFromBytes_Aes(
            byte[] cipherText,
            byte[] Key,
            byte[] IV)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("IV");

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;
            byte[] res = null;
            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.KeySize = 128;
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                //aesAlg.Padding = PaddingMode.Zeros;

                // Create a decryptor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {

                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            //plaintext = srDecrypt.ReadToEnd();
                            using (var memstream = new MemoryStream())
                            {
                                srDecrypt.BaseStream.CopyTo(memstream);
                                res = memstream.ToArray();
                            }
                        }
                    }
                }
            }

            return res;
        }
    }
}
