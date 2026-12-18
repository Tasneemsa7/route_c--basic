using System.Drawing;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace assigment3
{
    internal class Program
    {
        static void Main(string[] args)

        {
            #region 1- Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no
            //Console.WriteLine("Enter your number: ");
            //int.TryParse(Console.ReadLine(), out int number);
            //Console.Clear();
            //Console.WriteLine($"number is  :{number}");
            //if (number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("Yes");

            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}
            #endregion
            #region 2- Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive.
            //Console.WriteLine("enter a number: ");
            //int.TryParse(Console.ReadLine(), out int number2);
            //Console.Clear();
            //Console.WriteLine($"number is  :{number2}");
            //if (number2 < 0)
            //{
            //    Console.WriteLine("negative");
            //}
            //else
            //{
            //    Console.WriteLine("positive");
            //}
            #endregion
            #region 3- Write a program that takes 3 integers from the user then prints the max element and the min element.
            //Console.WriteLine("Enter frist number: ");
            //int.TryParse(Console.ReadLine(), out int n1);
            //Console.WriteLine("Enter second number: ");
            //int.TryParse(Console.ReadLine(), out int n2);
            //Console.WriteLine("Enter third number: ");
            //int.TryParse(Console.ReadLine(), out int n3);
            //Console.Clear();
            //Console.WriteLine($"First number is: {n1} , Second number is: {n2} , Third number is: {n3}");
            //if (n1 > n2 && n1 > n3)
            //{
            //    Console.WriteLine($"The max number is: {n1}");
            //    if (n2 > n3)
            //    {
            //        Console.WriteLine($"The min number is: {n3}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"The min number is: {n2}");
            //    }
            //}
            //else if (n2 > n1 && n2 > n3)
            //{
            //    Console.WriteLine($"The max number is: {n2}");
            //    if (n1 > n3)
            //    {
            //        Console.WriteLine($"The min number is: {n3}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"The min number is: {n1}");
            //    }
            //}
            //else if (n3 > n1 && n3 > n2)
            //{
            //    Console.WriteLine($"The max number is: {n3}");
            //    if (n1 > n2)
            //    {
            //        Console.WriteLine($"The min number is: {n2}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"The min number is: {n1}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("All numbers are equal");
            //}

            #endregion
            #region 4- Write a program that allows the user to insert an integer number then check If a number is even or odd
            //Console.WriteLine("Enter an integer number:");
            //int.TryParse(Console.ReadLine(), out int number4);
            //Console.Clear();
            //Console.WriteLine($"The number is: {number4}");
            //if (number4 % 2 == 0)
            //{
            //    Console.WriteLine("The number is even.");
            //}
            //else
            //{
            //    Console.WriteLine("The number is odd.");
            //}
            #endregion
            #region 5- Write a program that takes character from the user then if it is a vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).
            //Console.WriteLine("Enter a character:");
            //char ch = Console.ReadKey().KeyChar;
            //Console.Clear();
            //Console.WriteLine($"The character is: {ch}");
            //if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u' || ch == 'A' || ch == 'E' || ch == 'I' || ch == 'O' || ch == 'U')
            //{
            //    Console.WriteLine("The character is a vowel.");
            //}
            //else
            //{
            //    Console.WriteLine("The character is a consonant.");
            //}
            #endregion
            #region 6 - Write a program that allows the user to insert an integer then  print a multiplication table up to 12.
            //Console.WriteLine("Enter an integer:");
            //int.TryParse(Console.ReadLine(), out int number);
            //Console.Write(number * 1 + " ");
            //Console.Write(number * 2 + " ");
            //Console.Write(number * 3 + " ");
            //Console.Write(number * 4 + " ");
            //Console.Write(number * 5 + " ");
            //Console.Write(number * 6 + " ");
            //Console.Write(number * 7 + " ");
            //Console.Write(number * 8 + " ");
            //Console.Write(number * 9 + " ");
            //Console.Write(number * 10 + " ");
            //Console.Write(number * 11 + " ");
            //Console.Write(number * 12);
            #endregion

            #region 7 - Write a program that allows to user to insert number then print all even numbers between 1 to this number
        //    Console.WriteLine("Enter a number:");
        //    int.TryParse(Console.ReadLine(), out int number);
        //    Console.WriteLine($"Even numbers between 1 and {number} are:");

        //    int x = 2;
        //T:
        //    if (x <= number)
        //    {
        //        Console.Write(x + " ");
        //        x += 2;

        //    }

        //    goto T;
            #endregion
            #region 8- Write a program that takes two integers then prints the power.
            //Console.WriteLine("Enter frist number: ");
            //int.TryParse(Console.ReadLine(), out int n1);
            //Console.WriteLine("Enter second number: ");
            //int.TryParse(Console.ReadLine(), out int n2);
            //int power = n1 *n1*n1;
            //Console.WriteLine(power);
            #endregion
            #region 9- Write a program to input the month number and print the number of days in that month.
            //Console.WriteLine("enter month number:");
            //int month = int.Parse(Console.ReadLine());
            //int days = 0;
            //switch (month)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        days = 31;
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        days = 30;
            //        break;
            //    case 2:
            //        days = 28;
            //        break;
            //}
            //Console.WriteLine($"The number of days in month {month} is {days}.");
            #endregion
            #region 10- Within a company, the efficiency of workers is evaluated based on the duration required to complete a specific task. A worker's efficiency level is determined as follows: 
            /*-If the worker completes the job within 2 to 3 hours, they are considered highly efficient.
            - If the worker takes 3 to 4 hours, they are instructed to increase their speed.
            - If the worker takes 4 to 5 hours, they are provided with training to enhance their speed.
            - If the worker takes more than 5 hours, they are required to leave the company.
             To calculate the efficiency of a worker, the time taken for the task is obtained via user input from the keyboard
            */
            //Console.WriteLine("Enter the time taken to complete the task (in hours):");
            //int.TryParse(Console.ReadLine(), out int timeTaken);
            //if(timeTaken >= 2 && timeTaken < 3)
            //{
            //    Console.WriteLine("The worker is highly efficient.");
            //}
            //else if (timeTaken >= 3 && timeTaken < 4)
            //{
            //    Console.WriteLine("The worker is instructed to increase their speed.");
            //}
            //else if (timeTaken >= 4 && timeTaken < 5)
            //{
            //    Console.WriteLine("The worker is provided with training to enhance their speed.");
            //}
            //else if (timeTaken >= 5)
            //{
            //    Console.WriteLine("The worker is required to leave the company.");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a positive number.");
            //}

            #endregion





        }
    }
}
