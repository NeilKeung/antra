using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {   
            for( int i = 1; i <= 4; i++)
            {
                int curr = 0; 
                for( int j = curr; j <= 24; j += i){
                if(j > 0)
                    {
                        Console.Write(",");
                    }
                
                    Console.Write(j);
                }
                Console.WriteLine();
            }
        }
    }
}

