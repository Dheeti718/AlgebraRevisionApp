using System;
using System.Text;
using System.Security.Cryptography;

public static class Hash
{
    //-------------------------------------------------------------------------------
    // Function Name: CreateSalt
    // Inputs: none
    // Output: string - a unique salt encoded in Base64 format
    // Description: This function generates a unique salt using a cryptographic
    //              random number generator. The salt is 10 bytes long and is
    //              returned as a Base64 encoded string.
    //-------------------------------------------------------------------------------

    public static string CreateSalt()
    {
        var rng = new RNGCryptoServiceProvider();
        var buffer = new byte[10];
        rng.GetBytes(buffer);

        return Convert.ToBase64String(buffer);
    }

    //-------------------------------------------------------------------------------
    // Function Name: ComputeSha256Hash
    // Inputs: string rawData - the plain text password entered by the user
    //         string saltGenerated - the unique salt generated for the user
    // Output: string - the hashed password combined with the salt
    // Description: This function takes the plain text password and the unique salt as inputs,
    //              combines them, and computes the SHA256 hash of the combined string. 
    //              It returns the resulting hash as a hexadecimal string.
    //-------------------------------------------------------------------------------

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

