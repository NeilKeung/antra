using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {   
            Console.WriteLine("Please enter the time in the format of HH:MM:SS: ");
            TimeSpan time = TimeSpan.Parse(Console.ReadLine() ?? "00:00:00");

            if(time.Hours < 0 || time.Hours > 23 || time.Minutes < 0 || time.Minutes > 59 || time.Seconds < 0 || time.Seconds > 59)
            {
                Console.WriteLine("Invalid time format. Please enter a valid time in the format of HH:MM:SS.");
                return;
            } else if(time.Hours > 19 || time.Hours < 7)
            {
                Console.WriteLine("Good night!");
            } else if(time.Hours >= 7 && time.Hours <= 12)
            {
                Console.WriteLine("Good morning!");
            } else if(time.Hours > 12 && time.Hours <= 19)
            {
                Console.WriteLine("Good afternoon!");
            } 
        }
    }
}

