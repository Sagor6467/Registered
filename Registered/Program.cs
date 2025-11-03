using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Registered
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string rightUser="admin";
            string rightPassword="12345";



            Console.Write("Username: ");
            string user=Console.ReadLine();

            Console.Write("Password: ");
            string password=Console.ReadLine();

            Console.WriteLine();

            if(user == rightUser)
            {
                if(password == rightPassword)
                {
                    Console.WriteLine("Login Successful!");
                }
                else
                {
                    Console.WriteLine("Wrong Password!");
                }
            }
            else
            {
                Console.WriteLine("User not found!");
            }
                Console.ReadKey();

        }
    }
}
