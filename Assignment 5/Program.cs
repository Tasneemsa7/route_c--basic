using System.Drawing;

namespace Assignment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1 -.Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.
            //again:
            //Console.WriteLine("Enter the size of the identity matrix:");
            //bool flag = int.TryParse(Console.ReadLine(), out int n);
            //if (!flag || n<=0)
            //{
            //    goto again;
            //}
            //int[ ,] identityMatrix = new int[n, n];
            //for(int i=0; i< identityMatrix.Length; i++)
            //{
            //    int row = i / identityMatrix.GetLength(1);
            //    int column = i % identityMatrix.GetLength(1);

            //    if (row == column)
            //    {
            //        identityMatrix[row, column] = 1;
            //    }
            //    else
            //    {
            //        identityMatrix[row, column] = 0;
            //    }
            //}
            //Console.Clear();
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        Console.Write(identityMatrix[i, j] + " ");
            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region 2-Write a program in C# Sharp to find the sum of all elements of the array.
            //int[] numbers = { 10, 20, 30, 40, 50 };
            //int sum = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    sum += numbers[i];
            //}
            //Console.WriteLine("The sum of all elements in the array is: " + sum);
            #endregion
            #region 3- Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
            //int[] arr1 = { 10, 20, 30 };
            //Array.Sort(arr1);
            //int[] arr2 = { 40, 50, 60 };
            //Array.Sort(arr2);
            //int[] merge = new int[arr1.Length + arr2.Length];
            //Array.Copy(arr1, merge, arr1.Length);
            //Array.Copy(arr2, 0, merge, arr1.Length, arr2.Length);
            //Console.WriteLine(string.Join(", ", merge));
            #endregion
            #region 4- Write a program in C# Sharp to count the frequency of each element of an array.
            //int[] numbers = { 5, 5, 2, 5, 2, 8 };

            //bool[] visited = new bool[numbers.Length];

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (visited[i])
            //        continue;

            //    int count = 1;

            //    for (int j = i + 1; j < numbers.Length; j++)
            //    {
            //        if (numbers[i] == numbers[j])
            //        {
            //            count++;
            //            visited[j] = true;
            //        }
            //    }

            //    Console.WriteLine($"The frequency of {numbers[i]} is: {count}");
            //}
            #endregion
            #region 5-Write a program in C# Sharp to find maximum and minimum element in an array
            //int[] numbers = { 10, 20, 5, 30, 15 };

            //int min = numbers[0];
            //int max = numbers[0];

            //for (int i = 1; i < numbers.Length; i++)
            //{
            //    if (numbers[i] < min)
            //    {
            //        min = numbers[i];
            //    }

            //    if (numbers[i] > max)
            //    {
            //        max = numbers[i];
            //    }
            //}

            //Console.WriteLine($"Minimum = {min}");
            //Console.WriteLine($"Maximum = {max}");

            #endregion
            #region 6-Write a program in C# Sharp to find the second largest element in an array.
            //int[] numbers = { 10, 20, 5, 30, 15 };
            //Array.Sort(numbers);
            //Array.Reverse(numbers);
            //Console.WriteLine($"The second largest element is: {numbers[1]}");
            #endregion
            #region 7-write a program to find the longest distance between Two equal cells. In this example. The distance is measured by the number Of cells- for example, the distance between the first and the fourth cell is 2 (cell 2 and cell 3).
            //int[] numbers = { 7, 0, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };

            //int maxDistance = -1;

            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    for (int j = i + 1; j < numbers.Length; j++)
            //    {
            //        if (numbers[i] == numbers[j])
            //        {
            //            int distance = j - i - 1;

            //            if (distance > maxDistance)
            //            {
            //                maxDistance = distance;
            //            }
            //        }
            //    }
            //}

            //Console.WriteLine($"The longest distance is: {maxDistance}");
            #endregion
            #region 8-Given a list of space separated words, reverse the order of the words.
            //Console.WriteLine("Enter a sentence:");
            //string text = Console.ReadLine() ?? "";

            //string[] words = text.Split(' ');

            //Array.Reverse(words);

            //Console.WriteLine(string.Join(" ", words));
            #endregion
            #region 9- Write a program to create two multidimensional arrays of same size. Accept values from the user and store them in first array. Now copy all the elements of the first array on second array and print second array.
            //int[,] marks = new int[2, 4];

            //for (int i = 0; i < marks.Length; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out
            //        marks[i / marks.GetLength(1), i % marks.GetLength(1)]);
            //}

            //int[,] marks2 = new int[2, 4];

            //Array.Copy(marks, marks2, marks.Length);

            //Console.Clear();

            //for (int i = 0; i < marks2.Length; i++)
            //{
            //    Console.WriteLine(
            //        marks2[i / marks2.GetLength(1), i % marks2.GetLength(1)]);
            //}
            #endregion
            #region 10-Write a Program to Print One Dimensional Array in Reverse Order
            //int[] numbers = { 10, 20, 30, 40, 50 };

            //Array.Reverse(numbers);

            //Console.WriteLine(string.Join(" ", numbers));

            //OR 

            //int[] numbers = { 10, 20, 30, 40, 50 };

            //for (int i = numbers.Length - 1; i >= 0; i--)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            #endregion


        }
    }
}
