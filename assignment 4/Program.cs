namespace assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1- Write a program that allows the user to insert an integer then print all numbers between 1 to that number.
            //Console.WriteLine("Enter an integer:");
            //int.TryParse(Console.ReadLine(), out int n);
            //for (int i = 1; i <= n; i++)
            //{
            //    Console.Write(i + " ");
            //}
            #endregion
            #region 2- Write a program to create a Simple Calculator.
            //Console.WriteLine("Enter first number:");
            //double num1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Enter operator (+, -, *, /):");
            //char op = Convert.ToChar(Console.ReadLine());

            //Console.WriteLine("Enter second number:");
            //double num2 = Convert.ToDouble(Console.ReadLine());

            //switch (op)
            //{
            //    case '+':
            //        Console.WriteLine(num1 + num2);
            //        break;

            //    case '-':
            //        Console.WriteLine(num1 - num2);
            //        break;

            //    case '*':
            //        Console.WriteLine(num1 * num2);
            //        break;

            //    case '/':
            //        if (num2 != 0)
            //            Console.WriteLine(num1 / num2);
            //        else
            //            Console.WriteLine("Cannot divide by zero");
            //        break;

            //    default:
            //        Console.WriteLine("Invalid operator");
            //        break;
            //}

            #endregion
            #region 3- Write a program to allow the user to enter int and print the REVERSED of it
            //Console.WriteLine("Enter a number:");
            //int number = Convert.ToInt32(Console.ReadLine());
            //int reversed = 0;

            //while (number > 0)
            //{
            //    int digit = number % 10;
            //    reversed = reversed * 10 + digit;
            //    number = number / 10;
            //}

            //Console.WriteLine("Reversed number = " + reversed);

            #endregion
            #region 4-Write a program in C# Sharp to find prime numbers within a range of numbers.
            //Console.WriteLine("Enter the lower bound of the range:");
            //int.TryParse(Console.ReadLine(), out int lowerBound);

            //Console.WriteLine("Enter the upper bound of the range:");
            //int.TryParse(Console.ReadLine(), out int upperBound);

            //for (int num = lowerBound; num <= upperBound; num++)
            //{
            //    if (num < 2)
            //        continue;

            //    bool isPrime = true;

            //    for (int j = 2; j < num; j++)
            //    {
            //        if (num % j == 0)
            //        {
            //            isPrime = false;
            //            break;
            //        }
            //    }

            //    if (isPrime)
            //        Console.Write(num + " ");
            //}
            #endregion
            #region 5-Write a program in C# Sharp to convert a decimal number into binary without using an array.
            //Console.WriteLine("Enter a number to convert:");
            //int number = Convert.ToInt32(Console.ReadLine());

            //int binary = 0;
            //int place = 1;

            //while (number > 0)
            //{
            //    int remainder = number % 2;
            //    binary = binary + remainder * place;
            //    number = number / 2;
            //    place = place * 10;
            //}

            //Console.WriteLine("The Binary is " + binary);
            #endregion
        }
    }
}
