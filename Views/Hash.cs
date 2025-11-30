using System;
using System.Text;
using System.Security.Cryptography;

public static class Hash
{
    // function to generate a unique salt for each user
    public static string CreateSalt()
    {
        var rng = new RNGCryptoServiceProvider();
        var buffer = new byte[10];
        rng.GetBytes(buffer);

        return Convert.ToBase64String(buffer);
    }

    // function to hash plain text password entered by the user along with the randomly generated salt  
    public static string ComputeSha256Hash(string rawData, string saltGenerated)
    {
        // creates a SHA256
        using (SHA256 sha256Hash = SHA256.Create())
        {
            // ComputeHash returns a byte array
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData + saltGenerated));

            // converts the byte array to a string
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}

