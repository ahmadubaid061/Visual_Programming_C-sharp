// Using the OrderStatus enum from Question 14, ask the user to enter a status as text. Convert it to an
// enum value using Enum.TryParse(). Display a suitable message if the input is invalid. Also make the
// parsing case-insensitive


using System;
namespace enumTryParseDemo
{
    class EnumTryParse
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
            Console.Write("Enter Order Status: ");
            string value=Console.ReadLine();

            //using TryParse method for converting string to enum
            if(Enum.TryParse(value,true,out OrderStatus status))
            {
                Console.WriteLine("Member Name: "+status + " -  Int Value: "+ (int)status);
            }
            else
            {
                Console.WriteLine("Invalid Member type!");
            }   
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