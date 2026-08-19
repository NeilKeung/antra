using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {   
            Console.WriteLine("What is the numbers types would you like to know? or you can simply say 'all' to see the list of all number types."); 
            string numberType = Console.ReadLine() ?? ""; 

            switch (numberType?.Trim().ToLower())
            {
                case "all": 
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "Name", "Size (bytes)", "MinValue", "MaxValue");
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "sbyte", sizeof(sbyte), sbyte.MinValue, sbyte.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "byte", sizeof(byte), byte.MinValue, byte.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "short", sizeof(short), short.MinValue, short.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "ushort", sizeof(ushort), ushort.MinValue, ushort.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "int", sizeof(int), int.MinValue, int.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "uint", sizeof(uint), uint.MinValue, uint.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "float", sizeof(float), float.MinValue, float.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "long", sizeof(long), long.MinValue, long.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "ulong", sizeof(ulong), ulong.MinValue, ulong.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "double", sizeof(double), double.MinValue, double.MaxValue);
                    Console.WriteLine("{0, -10} {1, 5}, {2, 32}, {3, 30}", "decimal", sizeof(decimal), decimal.MinValue, decimal.MaxValue);
                    break;
                case "sbyte":
                    Console.WriteLine("The sbyte type is a signed 8-bit integer that can hold values from -128 to 127.");
                    break;
                case "byte":
                    Console.WriteLine("The byte type is an unsigned 8-bit integer that can hold values from 0 to 255.");
                    break;
                case "short":
                    Console.WriteLine("The short type is a signed 16-bit integer that can hold values from -32,768 to 32,767.");
                    break;
                case "ushort":
                    Console.WriteLine("The ushort type is an unsigned 16-bit integer that can hold values from 0 to 65,535.");
                    break;
                case "int":
                    Console.WriteLine("The int type is a signed 32-bit integer that can hold values from -2,147,483,648 to 2,147,483,647.");
                    break;
                case "uint":
                    Console.WriteLine("The uint type is an unsigned 32-bit integer that can hold values from 0 to 4,294,967,295.");
                    break;
                case "long":
                    Console.WriteLine("The long type is a signed 64-bit integer that can hold values from -9,223,372,036,854,775,808 to 9,223,372,036,854,775,807.");
                    break;
                case "ulong":
                    Console.WriteLine("The ulong type is an unsigned 64-bit integer that can hold values from 0 to 18,446,744,073,709,551,615.");
                    break;
                case "float":
                    Console.WriteLine("The float type is a single-precision floating-point number that can hold values from approximately ±1.5 x 10^-45 to ±3.4 x 10^38.");
                    break;
                case "double":
                    Console.WriteLine("The double type is a double-precision floating-point number that can hold values from approximately ±5.0 x 10^-324 to ±1.7 x 10^308.");
                    break;
                case "decimal":
                    Console.WriteLine("The decimal type is a 128-bit decimal number that can hold values from approximately ±1.0 x 10^-28 to ±7.9 x 10^28 with 28-29 significant digits.");
                    break;
                default:
                    Console.WriteLine("Invalid input. Please enter a valid number type or 'all' to see the list of all number types.");
                    break; 
            }
        }
    }
}

