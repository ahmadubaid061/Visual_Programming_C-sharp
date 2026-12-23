// Create an anonymous type to store a product's name, price, and category. Display all three properties. Then
// create a second anonymous object for another product and explain whether the two objects have the same
// anonymous type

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