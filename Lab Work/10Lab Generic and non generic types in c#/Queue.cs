// ------------------------------ Queue class ------------------------------
// Represents a first-in, first-out (FIFO) collection of objects
// Utilized for first-in, first-out access Of items
// Adding an item is termed "enqueue"
// Removing an item is termed "dequeue"
// Provides a structure for managing items in the Order they were added, similar to a
// queue data structure

// ---------------- Important Properties -------------------
// - Count – Returns the total number of elements.
// - IsReadOnly – Checks whether the Queue is read-only.
// - front – Gets the object at the beginning of the Queue without removing it.

//----------------- Important Methods -------------------
// - Enqueue – Adds an object to the end of the Queue.
// - Dequeue – Removes and returns the object at the beginning of the Queue.
// - Peek – Returns the object at the beginning of the Queue without removing it.
// - Clear – Removes all objects from the Queue.
// - Contains – Determines whether an element is in the Queue.
// - ToArray – Copies the Queue elements to a new array.
// - TrimExcess – Sets the capacity to the actual number of elements in the Queue, if that
// number is less than 90 percent of current capacity.


// -------------------------- Example Code -------------------
using System;
using System.Collections;

namespace CollectionsApplication {
    class Program {
        static void Main(string[] args) {
            Queue q = new Queue();

            q.Enqueue('A');
            q.Enqueue('M');
            q.Enqueue('G');
            q.Enqueue('W');

            Console.WriteLine("Current queue: ");
            foreach (char c in q) Console.Write(c + " ");

            Console.WriteLine();
            q.Enqueue('V');
            q.Enqueue('H');
            Console.WriteLine("Current queue: ");
            foreach (char c in q) Console.Write(c + " ");

            Console.WriteLine();
            Console.WriteLine("Removing some values ");
            char ch = (char)q.Dequeue();
            Console.WriteLine("The removed value: {0}", ch);
            ch = (char)q.Dequeue();
            Console.WriteLine("The removed value: {0}", ch);

            Console.ReadKey();
        }
    }
}
