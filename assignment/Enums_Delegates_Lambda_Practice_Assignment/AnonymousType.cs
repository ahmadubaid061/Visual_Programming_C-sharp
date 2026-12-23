using System;
namespace anonymousTypeDemo
{
    class AnonymousType
    {
        static void Main()
        {
            
            var car = new { Name = "GLI", Price = 30000, Category = "Vehicle" };
            Console.WriteLine("Car Name: "+car.Name + " -  Price: "+ car.Price + " -  Category: "+ car.Category);
            var cat = new { Name = "Persian", Price = 1000, Category = "Animal" };

            Console.WriteLine("Comparing two anonymous types: ");
            if (car.Equals(cat))
            {
                Console.WriteLine("Both are same");
            }
            else
            {
                Console.WriteLine("Both are different");
            }

        }
    }
}