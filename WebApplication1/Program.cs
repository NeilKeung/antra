using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {   
            Console.WriteLine("Let customize your own hacker name");
            Console.WriteLine("what is your favorite color?");
            string favoriteColor = Console.ReadLine();

            Console.WriteLine("what is your astrology sign?");
            string astrologySign = Console.ReadLine(); 

            Console.WriteLine("what is your street number?"); 

            short streetNumber = Convert.ToInt16(Console.ReadLine());
        
            string hackerName = favoriteColor + astrologySign + streetNumber;
            Console.WriteLine("Your custom hacker name is: " + hackerName);
        }
    }
}

