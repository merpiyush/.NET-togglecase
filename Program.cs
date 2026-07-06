using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace togglecase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string name;
            Console.WriteLine("Enter your name to convert into Togle Case:");

            name = Console.ReadLine();

            foreach(char ch in name) { 
                if(char.IsUpper(ch))
                {
                    Console.Write(char.ToLower(ch));
                }
                else if (char.IsLower(ch))
                {
                    Console.Write(char.ToUpper(ch));
                }
                else
                {
                    Console.Write(ch);
                }
            }

        }
    }
}
