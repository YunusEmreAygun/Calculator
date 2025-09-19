using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleTekrar3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            double number1;
            double number2;
            double result;
            char operand;
            char answer;

            while (true)
            {

                Console.WriteLine("Please enter first number. ");
                while (true)
                {
                    if (double.TryParse(Console.ReadLine(), out number1) == false)
                    {
                        Console.WriteLine("Please enter first number correctly. ");
                    }
                    else
                    {
                        break;
                    }

                }

                Console.WriteLine("Please enter second number. ");
                while (true)
                {
                    if (double.TryParse(Console.ReadLine(), out number2) == false)
                    {
                        Console.WriteLine("Please enter second number correctly. ");
                    }

                    else
                    {
                        break;
                    }

                }
                Console.WriteLine("Please enter your operand (+) (-) (*) (/) (%)");
                switch (operand = char.Parse(Console.ReadLine()))
                {
                    case '+':
                        result = number1 + number2;
                        Console.WriteLine($"Result is : {result} ");
                        break;
                    case '-':
                        result = number1 - number2;
                        Console.WriteLine($"Result is : {result} ");
                        break;
                    case '*':
                        result = number1 * number2;
                        Console.WriteLine($"Result is : {result} ");
                        break;
                    case '%':
                        result = number1 % number2;
                        Console.WriteLine($"Result is : {result} ");
                        break;
                    case '/':
                        if (number2 == 0)
                        {
                            Console.WriteLine("ERROR cannot be divided into zero.");
                            break;
                        }
                        result = number1 / number2;
                        Console.WriteLine($"Result is : {result} ");
                        break;
                    default:
                        Console.WriteLine("ERROR something went wrong.");
                        break;
                }

                while (true)
                {
                    Console.WriteLine("Do you want to continue ? (Y/N)");

                    try
                    {
                        answer = char.ToUpper(char.Parse(Console.ReadLine()));
                    }
                    catch
                    {
                        Console.WriteLine("Please enter a valid character.");
                        continue;
                    }

                    if (answer == 'Y')
                    {
                        break;
                    }
                    else if (answer == 'N')
                    {
                        Console.WriteLine("Thank you for using this service. Press enter to exit");
                        Console.Read();
                        Environment.Exit(0);
                    }
                    else
                    {
                        Console.WriteLine("Please enter an appropriate answer.");
                    }
                }
            }

        }
    }
}
