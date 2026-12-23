/// Create an enum named OrderStatus with the members Pending, Processing, Shipped, and
// Delivered. 
// Write a program that stores a status in a variable, displays its name, and displays its underlying
// integer value.


using System;
namespace enumdeclarationDemo
{
    class EnumDeclaration
    {
         enum OrderStatus
            {
                Pending,
                Processing,
                Shipped,
                Delivered
            };
        static void Main()
        {
           
            OrderStatus status=OrderStatus.Processing;
            //using switch statment for printing the value dynamically
            switch (status)
            {
                case OrderStatus.Delivered:
                    Console.WriteLine("Member Name: "+OrderStatus.Delivered + " -  Int Value: "+ (int)OrderStatus.Delivered);
                    break;
                case OrderStatus.Pending:
                    Console.WriteLine("Member Name: "+OrderStatus.Pending + " -  Int Value: "+ (int)OrderStatus.Pending);
                    break;
                case OrderStatus.Processing:
                    Console.WriteLine("Member Name: "+OrderStatus.Processing + " -  Int Value: "+ (int)OrderStatus.Processing);
                    break;
                case OrderStatus.Shipped:
                    Console.WriteLine("Member Name: "+OrderStatus.Shipped + " -  Int Value: "+ (int)OrderStatus.Shipped);
                    break;
                default:
                    Console.WriteLine("Invalid Member type!");
                    break;
            }

        }
        
    }
}