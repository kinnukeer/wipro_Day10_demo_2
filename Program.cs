using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Day10_demo_2
{
    public class Program
    {
        // created a hash value for a password using SHA256
        static void Main(string[] args)
        {
            // created a hash value for a password using SHA256
            string password = "my_secure_password";

            string hashedPassword;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashedBytes = sha256.ComputeHash(passwordBytes);
               // byte[] hashBytes = null;
                hashedPassword = Convert.ToBase64String(hashedBytes);
            }
            Console.WriteLine("storde hash: " + hashedPassword);

            //matching the password during login with the help of hash value
            string loginPassword = "my_secure_password";
            string loginHash;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] loginBytes = Encoding.UTF8.GetBytes(loginPassword);
                byte[] loginHashBytes = sha256.ComputeHash(loginBytes);
                // byte[] hashBytes = null;
                loginHash = Convert.ToBase64String(loginHashBytes);

            }
            bool isValid = hashedPassword == loginHash;
            Console.WriteLine("password match: " + isValid);



        }
    }
}
