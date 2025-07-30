using System.ComponentModel.Design;
using System.Numerics;

namespace assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 01
            Console.WriteLine("enter the number ");
            int number = int.Parse(Console.ReadLine());

            for (int i = 1; i <= number; i++)

                if (i != number)
                {
                    Console.WriteLine(i + " , ");
                }
                else
                {
                    Console.WriteLine(number);
                }

            #endregion
            #region 02

            Console.WriteLine("enter the number ");
            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 12; i++)
            {
                Console.WriteLine(i * num + " ");
            }

            #endregion
            #region 03

            Console.WriteLine("enter the number ");
            int nummm = int.Parse(Console.ReadLine());

            for (int i = 2; i <= nummm; i += 2)
            {

                Console.WriteLine(i + " ");

            }
            #endregion
            #region 04

            Console.WriteLine("enter the numder ");
            int math = int.Parse(Console.ReadLine());

            Console.WriteLine(" enter the exponent ");
            int exponent = int.Parse(Console.ReadLine());

            long result = 1;
            for (int i = 1; i <= exponent; i++)
            {
                result *= math;

            }

            Console.WriteLine($" result = {result}");
            #endregion
            #region 05

            int[] marks = new int[5];

            Console.WriteLine("enter your subject marks");

            int total = 0;

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($" subject {i + 1}");
                marks[i] = Convert.ToInt32(Console.ReadLine());

                total += marks[i];

            }
            int average = total / 5;

            int percentag = (total * 100) / 500;

            Console.WriteLine($"total marks{total}");
            Console.WriteLine($"averge marks{average}");
            Console.WriteLine($"percentag marks{percentag}");


            #endregion
            #region 06

            Console.WriteLine("int the number of month");
            int month = Convert.ToInt32(Console.ReadLine());

            int days;

            switch (month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    days = 31;
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    days = 30;
                    break;
                case 2:
                    days = 28;
                    break;

                default:
                    Console.WriteLine("Invalid month number. Please enter a number between 1 and 12.");
                    return;
            }

            Console.WriteLine($"the month days is {days}");

            #endregion
            #region 07

            Console.WriteLine("simple calculater ");

            Console.WriteLine("enter the first number ");
            double num1 = double.Parse(Console.ReadLine());

            Console.WriteLine("enter the second number ");
            double num2 = double.Parse(Console.ReadLine());

            Console.WriteLine("enter the operator ( +,- ,*,/");
            char op = Convert.ToChar(Console.ReadLine());

            double result1 = 0;

            if (op == '+')
            {
                result1 = num1 + num2;
            }
            else if (op == '-')
            {
                result1 += num1 - num2;
            }
            else if (op == '*')
            {
                result1 = num1 * num2;
            }
            else if (op == '/')
            {
                result1 = num1 / num2;
            }
            else
            {
                Console.WriteLine("invalid operator ");
            }
            Console.WriteLine($"result = {result1}");





            #endregion
            #region 08

            Console.WriteLine("enter the integer number ");
            int numbber = Convert.ToInt32(Console.ReadLine());

            int reverced = 0;

            while (numbber != 0)
            {
                int digit = numbber % 10;
                reverced = reverced * 10 + digit;
                numbber = numbber / 10;
            }
            Console.WriteLine($"the reverced number is {reverced}");
            #endregion
            #region 09

            Console.WriteLine("Enter coordinates of 3 points:");

            Console.Write("x1: ");
            double x1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("y1: ");
            double y1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("x2: ");
            double x2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("y2: ");
            double y2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("x3: ");
            double x3 = Convert.ToDouble(Console.ReadLine());

            Console.Write("y3: ");
            double y3 = Convert.ToDouble(Console.ReadLine());

            double area = 0.5 * Math.Abs(x1 * (y2 - y3) +
                                         x2 * (y3 - y1) +
                                         x3 * (y1 - y2));

            if (area == 0)
            {
                Console.WriteLine("The points lie on a straight line.");
            }
            else
            {
                Console.WriteLine("The points donnot  lie on a straight line.");


                #endregion
            #region 010

                Console.WriteLine(" enter the hours taken");
                int time = int.Parse(Console.ReadLine());

                if (time > 2 && time <= 3)
                {
                    Console.WriteLine(" considered highly efficient");
                }
                else if (time > 3 && time <= 4)
                {
                    Console.WriteLine("instructed to increase their speed");
                }
                else if (time > 4 && time <= 5)
                {
                    Console.WriteLine("provided with training to enhance their speed");
                }
                else if (time > 5)
                {
                    Console.WriteLine("required to leave the company");
                }
                else 
                { 
                 Console.WriteLine("invalid input");
                }

            #endregion
            }
        }
    }
}





