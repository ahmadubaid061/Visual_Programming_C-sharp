using System;

namespace EnumDemo
{
    // 1. Initialize (define) the enum
    // By default: Pending = 0, Shipped = 1, Delivered = 2, Cancelled = 3
    enum OrderStatus
    {
        Pending = 1,    // You can also set custom starting numbers
        Shipped = 2,
        Delivered = 3,
        Cancelled = 4
    }

    class enums
    {
        static void Main()
        {
            // 2. Using the enum (creating a variable)
            OrderStatus currentStatus = OrderStatus.Shipped;
            Console.WriteLine("Current Status: " + currentStatus); // Output: Shipped

            // 3. Type casting Enum -> int (useful for saving to a database)
            int statusNumber = (int)currentStatus;
            Console.WriteLine("Status as int: " + statusNumber);   // Output: 2

            // 4. Type casting int -> Enum (useful when reading back from a database)
            int savedCodeFromDb = 3;
            OrderStatus restoredStatus = (OrderStatus)savedCodeFromDb;
            Console.WriteLine("Restored Status: " + restoredStatus); // Output: Delivered

            // 5. Practical use: switch statement
            switch (restoredStatus)
            {
                case OrderStatus.Pending:
                    Console.WriteLine("Your order is being prepared.");
                    break;
                case OrderStatus.Shipped:
                    Console.WriteLine("Your order is on the way!");
                    break;
                case OrderStatus.Delivered:
                    Console.WriteLine("Your order has arrived.");
                    break;
                case OrderStatus.Cancelled:
                    Console.WriteLine("Your order was cancelled.");
                    break;
            }
        }
    }
}