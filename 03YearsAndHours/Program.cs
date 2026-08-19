using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {   
            Console.WriteLine("I can tell you exact how long is 1 centuries in years, months, days, hours, minutes and seconds. Please enter the number of centuries you want to convert:"); 
            short centry = short.Parse(Console.ReadLine() ?? "0");

            int years = centry * 100;
            int days = (int)(years * 365.2425);
            int hours = days * 24;
            int minutes = hours * 60;
            long seconds = (long)minutes * 60;
            long milliSeconds = seconds * 1000;
            ulong microSeconds = (ulong) milliSeconds * 1000;


            Console.WriteLine("{0} centuries = {1} years = {2} days = {3} hours = {4} minutes = {5} seconds = {6} milliseconds = {7} microseconds", centry, years, days, hours, minutes, seconds, milliSeconds, microSeconds);
        }
    }
}

