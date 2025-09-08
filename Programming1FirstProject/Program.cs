using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programming1FirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            int health = 100;
            Console.WriteLine("My health is: ");
            Console.WriteLine(health);
            Console.WriteLine("Press a button");
            Console.ReadKey();
            Console.Clear();


            health = health - 20;
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("Ouch you got hit by an attack");
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("My health is: ");
            Console.WriteLine(health);
            Console.ReadKey();

        }
    }
}
