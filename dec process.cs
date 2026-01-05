using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        // Strings from smethod_34 (Process killer - security software)
        string[] method34Strings = {
            "hgsLoRCFowHEFaiZ24Tm4w==",
            "hyND10q/Gct0fSgKnmVrpQ==",
            "nwUYcPZACaihAjvclXYFDA==",
            "0zOPwZmqcWlcoCwZVsCiEA==",
            "MiGtxZM6ypMhV0QP2DUZPw==",
            "hIvIBuOh1Hbad4cssdzObQ==",
            "KJGrHQcBKmibYJv4Rg2oeQ==",
            "H7jtg1tgyxC2cKqM6J/IpQ==",
            "itdbDWvkC1oMfeFAiNP37Q==",
            "jfpwGvCL86GIhgKjUbIKFQ==",
            "AkpmnuxN1PoJWEnPEh7RRA==",
            "jQGQKLpwQwg1OB/xlv8xPw==",
            "2YQ4oFVhLASjCtX984MKaQ==",
            "Rdv/i+D2zOrcRwM3GKgNog==",
            "qxwKKRXOAnhjnaQFTE7RFQ==",
            "+kRXtxxlq9UNH0xkfXnwXA==",
            "qiuTLBRlsNF1qVI1HBdzew==",
            "v/X3jo2U4AXkHGQvVxIU7g==",
            "baRBtCOGmlADmyS4gZI+og==",
            "BAdL8mZS8WoQZvjwihHo7A==",
            "9RprxB4iapr5SMXZu5qvVQ==",
            "hdQE8w9zn+/yuM02VtngDw==",
            "ZNEWu/iCJwgz1mgF0dRcqw==",
            "FMzk2sQzjsOFdcYdxvQPCQ==",
            "NQhoXvF73M1kJlAMEo+VDg==",
            "EbCCcXnqlGjCKmxcPuRuOA==",
            "104G1C4dVS1cP/AqCNl/AA==",
            "H7PikNhZXmObhNrFe4IGiQ=="
        };
        
        // Strings from smethod_35 (Window title killer)
        string[] method35Strings = {
            "XyUC0YMNp2KCMC7ARQHfsw=="
        };
        
        Console.WriteLine("Decrypting Process Killer Strings (smethod_34)...");
        Console.WriteLine("================================================\n");
        
        foreach (var enc in method34Strings)
        {
            try
            {
                string result = Decrypt(enc);
                Console.WriteLine($"Encrypted: {enc}");
                Console.WriteLine($"Decrypted: {result}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encrypted: {enc}");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
            }
        }
        
        Console.WriteLine("\nDecrypting Window Title Killer Strings (smethod_35)...");
        Console.WriteLine("=====================================================\n");
        
        foreach (var enc in method35Strings)
        {
            try
            {
                string result = Decrypt(enc);
                Console.WriteLine($"Encrypted: {enc}");
                Console.WriteLine($"Decrypted: {result}");
                Console.WriteLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Encrypted: {enc}");
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
            }
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
    
    // Your exact decryption method from earlier
    static string Decrypt(string input)
    {
        string strPassword = "amp4Z0wpKzJ5Cg0GDT5sJD0sMw0IDAsaGQ1Afik6NwXr6rrSEQE=";
        string s = "aGQ1Afik6NampDT5sJEQE4Z0wpsMw0IDAD06rrSswXrKzJ5Cg0G=";
        string strHashName = "SHA1";
        int iterations = 2;
        int num = 256;
        string s2 = "@1B2c3D4e5F6g7H8";
        
        byte[] bytes = Encoding.ASCII.GetBytes(s2);
        byte[] bytes2 = Encoding.ASCII.GetBytes(s);
        byte[] array = Convert.FromBase64String(input);
        
        PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(strPassword, bytes2, strHashName, iterations);
        byte[] bytes3 = passwordDeriveBytes.GetBytes(num / 8);
        
        ICryptoTransform transform = new RijndaelManaged
        {
            Mode = CipherMode.CBC
        }.CreateDecryptor(bytes3, bytes);
        
        MemoryStream memoryStream = new MemoryStream(array);
        CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Read);
        byte[] array2 = new byte[array.Length];
        int count = cryptoStream.Read(array2, 0, array2.Length);
        
        memoryStream.Close();
        cryptoStream.Close();
        
        return Encoding.UTF8.GetString(array2, 0, count);
    }
}