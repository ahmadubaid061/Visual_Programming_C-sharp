// ------------------------------- Generic List Class -------------------------------
// - List<T> is a collection of strongly typed objects.
// - Accessible by index, allowing direct access to elements.
// - Provides methods for sorting, searching, and modifying the list.
// - It is the generic version of the ArrayList'.
// - Belongs to the ' System.Collections.Generic' namespace.

// --------------------------------- Characteristics -------------------
// List<T> equivalent of the ArravList, which implements
// It comes under System.Collection.Generic namespace.
// List<T> can contain elements Of the specified type. It provides compile-time type
// checking and doesn't perform boxing-unboxing because it is generic.
// Elements can be added using the Add(), AddRange() methods or collection-initializer syntax.
// Elements can be accessed by passing an index e.g. myList[10]. Indexes start from zero.
// Elements can be removed using Remove(), RemoveAt(), RemoveRange() methods.
//  List<T> performs faster and less error-prone than the ArrayList.

// -------------------------- Example Code -------------------
using System;
using System.Collections.Generic;

public class Student {
    public int Id { get; set; }
    public string Name { get; set; }
}

public class Program {
    public static void Main() {
        // adding elements using Add() method
        var primeNumbers = new List<int>();
        primeNumbers.Add(1);
        primeNumbers.Add(3);
        primeNumbers.Add(5);
        primeNumbers.Add(7);
        Console.WriteLine("No of elelemts: " + primeNumbers.Count);

        var cities = new List<string>();
        cities.Add("New York");
        cities.Add("London");
        cities.Add("Mumbai");
        cities.Add("Chicago");
        cities.Add(null); // null is allowed
        Console.WriteLine("No of elelemts: " + cities.Count);

        // adding elements using collection initializer syntax
        var bigCities = new List<string>() { "New York", "London", "Mumbai", "Chicago" };
        Console.WriteLine("No of elelemts: " + bigCities.Count);

        var students = new List<Student>() {
            new Student() { Id = 1, Name = "Bill" },
            new Student() { Id = 2, Name = "Steve" },
            new Student() { Id = 3, Name = "Ram" },
            new Student() { Id = 4, Name = "Abdul" }
        };

        Console.WriteLine("No of elelemts: " + students.Count);
    }
}