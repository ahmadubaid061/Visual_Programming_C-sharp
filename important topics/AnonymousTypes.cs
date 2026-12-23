// Anonymous types let you create a temporary, read-only object without defining a class first.

using System;

namespace AnonymousTypesDemo
{
    class AnonymousTypes
    {
        static void Main()
        {
            // 1. Create an anonymous type using 'var' and 'new { ... }'
            var student = new
            {
                Name = "Ubaid",
                Semester = 5,
                GPA = 3.6
            };

            // 2. Access properties just like a normal object
            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Semester: {student.Semester}");
            Console.WriteLine($"GPA: {student.GPA}");

            // 3. Note: Properties are read-only (this line would cause a compile error)
            // student.Semester = 6;
        }
    }
}