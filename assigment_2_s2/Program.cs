namespace assigment_2_s2
{
    internal class Program
    {
        static void Main()
        {
            #region Write a program that allows the user to enter a number then print it.
            //int x = 30;
            //Console.WriteLine(x);
            #endregion
            #region Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen
            //int x = 10; //declare variable from type int 'x' & clr allocate 4 initialized byte at stack  
            //int y = 20;//declare variable from type int 'y' & clr allocate 4 initialized byte at stack
            //x = y;  // x takes a copy of y , and both x and y are equal to 20
            //Console.WriteLine("after equal ");
            //Console.WriteLine(x);//20
            //Console.WriteLine(y); //20
            //x = 80; // The value of x changes, but y remains 20 because x and y are value-type variables.
            //Console.WriteLine("after modify");
            //Console.WriteLine(x); // the value of x changes to 80 while y remains 20
            //Console.WriteLine(y);// 20
            #endregion
            #region Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
            //point p1 = new point();
            //// declare for reference from type 'point' 'p1'
            //// CLR will allocate 4 bytes at stack for ref 'p1'
            //// Allocate required bytes at heap [8 bytes] [x,y]
            //// initiallize for allocated bytes with deafult value [x = 0 , y = 0]
            //// assign ref 'p1' for allocated object
            //p1.x = 10;
            //p1.y = 20;
            //Console.WriteLine("print reference value of p1");
            //Console.WriteLine(p1.x);
            //Console.WriteLine(p1.y);
            //point p2 = new point();
            //// declare for reference from type 'point' 'p2'
            //// CLR will allocate 4 bytes at stack for ref 'p2'
            //// Allocate required bytes at heap [8 bytes] [x,y]
            //// initiallize for allocated bytes with deafult value [x = 0 , y = 0]
            //// assign ref 'p2' for allocated object
            //Console.WriteLine("print reference value of p2");
            //Console.WriteLine(p2.x);
            //Console.WriteLine(p2.y);
            //p2 = p1; // p1 and p2 refer to the same object in memory.
            //p1.x = 80; // Changing the object through p1 also affects the object accessed by p2.
            //Console.WriteLine("modifying the object through one variable ");
            //Console.WriteLine(p1.x);
            //Console.WriteLine(p2.x);
            #endregion
        }
    }
}
