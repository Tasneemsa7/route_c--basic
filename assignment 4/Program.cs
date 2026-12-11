namespace assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1- Write a program that allows the user to insert an integer then print all numbers between 1 to that number.
            Console.WriteLine("Enter an integer:");
            int.TryParse(Console.ReadLine(), out int n);
            for (int i = 1; i <= n; i++)
            {
                Console.Write(i + " ");
            }
            #endregion
        }
    }
}
