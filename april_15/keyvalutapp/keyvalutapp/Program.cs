using Azure.Identity;
using Azure.Security.KeyVault.Keys;
using Azure.Security.KeyVault.Keys.Cryptography;
using System.Text;

namespace keyvalutapp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string tenantId = "8de04ddd-a809-4b23-aba2-e9d221ead75d";
            string clientId = "fa71ba1b-2847-4aed-90e3-021ec14c39b8";
            string clientSecret = "OMG8Q~NDFRqhQtLEmbeWCRM4AnZprfUMmkiUMb~t";


            var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);

            string vaultUrl = "https://firstkey.vault.azure.net/";
            string keyName = "Administratorkey";


            var keyClient = new KeyClient(new Uri(vaultUrl), credential);

            KeyVaultKey key;

            key = await keyClient.GetKeyAsync(keyName);

            string originalText = "Sensitive order data for CloudXeus Technology Services";
            byte[] plaintextBytes = Encoding.UTF8.GetBytes(originalText);

            var cryptoClient = new CryptographyClient(key.Id, credential);

            EncryptResult encryptResult = await cryptoClient.EncryptAsync(
                EncryptionAlgorithm.RsaOaep,
                plaintextBytes);

            Console.WriteLine("Encrypted text (Base64):");
            Console.WriteLine(Convert.ToBase64String(encryptResult.Ciphertext));

            DecryptResult decryptResult = await cryptoClient.DecryptAsync(
                EncryptionAlgorithm.RsaOaep,
                encryptResult.Ciphertext);

            string decryptedText = Encoding.UTF8.GetString(decryptResult.Plaintext);

            Console.WriteLine("\nDecrypted text:");
            Console.WriteLine(decryptedText);

            Console.ReadLine();

        }
    }
}
