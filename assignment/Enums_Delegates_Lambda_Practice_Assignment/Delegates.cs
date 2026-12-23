

using System;
namespace DelegatesDemo
{
    class Delegates
    {
        public delegate int Calculation(int a,int b);
        public static int Add(int a,int b)
        {
            return a+b;
        }

        public static int Multiply(int a,int b)
        {
            return a*b;
        }
        static void Main()
        {
            Calculation add=Add;
            Calculation mul=Multiply;

            Console.WriteLine("Sum is: "+ (add?.Invoke(5,6)??0));
            Console.WriteLine("Product is: "+ (mul?.Invoke(5,6)??0));

            //using anonymous method for division
            Calculation div=(a,b)=> { return a/b; };
            Console.WriteLine("Quotient is: "+ (div?.Invoke(5,6)??0));


            //using lambda method for subtraction

            Calculation sub=(a,b)=> { return a-b; };

            Console.WriteLine("Difference is: "+ (sub?.Invoke(5,6)??0));

        }
    }
}