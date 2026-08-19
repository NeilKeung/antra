using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please enter your birthday in the format of MM/DD/YYYY: ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine() ?? "01/01/2010"); 

            DateTime currentDate = DateTime.Today;

            TimeSpan ageSpan = currentDate - birthDate;

            Console.WriteLine("You are {0} days old.", ageSpan.Days);
            DateTime anniversarySpan = currentDate + new TimeSpan(1000, 0, 0, 0);
            Console.WriteLine("Your next 1000-day anniversary will be on {0}.", anniversarySpan.ToString("MM/dd/yyyy"));

        }
    }
}

