using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;

class Program
{
    static void Main()
    {
        string[] encrypted = {
            "jt4JXyzFY+P3zf6k/0mkCA==",
            "WY/qFt+dX2Df9KlaXwh7Dg==",
            "yELl4NlRz7vMnB6B63zUbg==",
            "K0ocYJdpSlFAvhxHrgztFQgMSAGTR4Y34Eo23ag/X4fpmLi/O+20Ac6XwZSCbadNtIahNa80MTpAMCWN3QkiFxfHyRWD2OvLT9n8OC99lDs=",
            "1jb8AudXf9ptWpuwzIAMvw==",
            "84htGJR8cIVATCAwL9pcMw==",
            "h70oAKbD4BDUEdcNDLfT7A==",
            "cWUeT8dJU4KfzxUEgGflzQ==",
            "yMoIiuptFRNwZOPvAyqhmg==",
            "Akq+/Qobe3bW+jdjmv5oI5U7Z9BdClsizpKUb3HtChUz3SNJfwOuCb74yondCL96",
            "2gmpUSTRiqizmMfeyej8rg==",
            "3zgKylgTkBqowbdc1z3NjnOEOX1XUI3LNA3+hElyKGNAmHbSmG27g9WFRVrlNY55jpM+FkaD9WRWS635QlIX5/ibNLvQyXvdiAKH0aItVK8=",
            "IM8Uo3VnEo8+NZZe2fa0dXus9/sV0JbokGsD4pmezO4=",
            "sVwFqXRLowh8CLinjGShmvwkP/HJe+PEKnpAjztiSYLzEzFUl02LRRpTMo2ZMepGpFPuVXVhTekuaweEQr8yJslI3Kp9/az1XhTLAHY9NjSXoRKnfQgpYCkBqWy+uuQG",
            "sVwFqXRLowh8CLinjGShmnVlfUBhYzZZvGP2EPorjn2d+IF7E23Ep4Dh19zbqT6A",
            "hyNN5z+7qAsS695lDXLuHg==",
            "PpBkJ0OT3vPrPV9amh3tIw==",
            "FtO3o9x/w+Ole8I84aAzLw==",
            "Nhb0LLM4pbr57CcU1BqWFw=="
        };
        
        Console.WriteLine("Decrypting malware strings...");
        Console.WriteLine("==============================\n");
        
        foreach (var enc in encrypted)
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