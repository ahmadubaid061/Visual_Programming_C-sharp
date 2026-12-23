// A delegate is a type-safe variable that holds a reference to a method, allowing you to pass methods as parameters.

using System;

namespace DelegatesDemo
{
    // 1. Define a delegate type
    // Any method matching this signature (returns int, takes two ints) can be stored in it
    delegate int MathOperation(int a, int b);

    class Delegates
    {
        // Normal methods that match the delegate signature
        static int Add(int x, int y)
        {
            return x + y;
        }

        static int Multiply(int x, int y)
        {
            return x * y;
        }

        // 4. A function that accepts a delegate (a function) as a parameter
        static void CalculateAndPrint(int num1, int num2, MathOperation operation)
        {
            int result = operation?.Invoke(num1, num2) ?? 0; // Call the passed-in function
            //the invoke method is used to call the method that the delegate points to. The null-conditional operator (?.) ensures that if the delegate is null, it won't throw an exception, and instead will return 0.
            Console.WriteLine("Result: " + result);
        }

        static void Main()
        {
            // 2. Assign a function to a variable of the delegate type
            MathOperation op = Add;

            // 3. Use (invoke) the delegate variable directly
            Console.WriteLine("Direct call (Add): " + op(10, 5)); // Output: 15

            // Change the function stored inside the same variable
            op = Multiply;
            Console.WriteLine("Direct call (Multiply): " + op(10, 5)); // Output: 50

            // 5. Pass the delegate variable as a parameter to another function
            Console.WriteLine("\n--- Passing functions as parameters ---");
            CalculateAndPrint(6, 4, op);       // Passes Multiply -> Output: 24
            CalculateAndPrint(6, 4, Add);      // You can also pass a matching method directly -> Output: 10
        }
    }
}