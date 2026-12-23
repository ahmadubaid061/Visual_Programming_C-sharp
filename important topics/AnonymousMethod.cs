// An anonymous method lets you write a method inline without a name, directly where a delegate is expected.

using System;

namespace AnonymousMethodsDemo
{
    // 1. Define the delegate type (same as before)
    delegate int MathOperation(int a, int b);

    class AnonymousMethod
    {
        // A method that takes a delegate as a parameter
        static void CalculateAndPrint(int num1, int num2, MathOperation operation)
        {
            int result = operation?.Invoke(num1, num2) ?? 0; // Call the passed-in function
            Console.WriteLine("Result: " + result);
        }

        static void Main()
        {
            // 2. Assign an anonymous method directly to a delegate variable
            // Notice: no method name—just 'delegate (parameters) { body }'
            MathOperation subtract = delegate (int x, int y)
            {
                return x - y;
            };

            Console.WriteLine("Direct call (Subtract): " + subtract(10, 4)); // Output: 6

            // 3. Pass an anonymous method directly as a parameter without creating a named method at all
            Console.WriteLine("\n--- Passing anonymous method directly ---");
            CalculateAndPrint(10, 5, delegate (int x, int y)
            {
                return x / y;
            }); // Output: 2

            // WHEN TO USE ANONYMOUS METHODS:
            // - For short, one-time logic that you only need in one place (e.g., a quick calculation, event handler, or callback).
            // - When you don't want to clutter your class with tiny helper methods you'll never reuse.
            // - Note: In modern C#, Lambda expressions ( (x, y) => x / y ) are usually preferred over anonymous methods because they are shorter.

            // WHEN NOT TO USE ANONYMOUS METHODS:
            // - When the logic is long or complex (hard to read when buried inside another method call).
            // - When you need to reuse the same logic in multiple places (use a normal named method instead).
            // - When you need to easily unsubscribe from an event later (you can't cleanly remove an unnamed method).
        }
    }
}