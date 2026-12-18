// -------------------------- Stack Class --------------------------
// - Represents a simple last-in-first-out (LIFO) non-generic collection of objects
// - Provides methods to push, pop, and peek items in the stack
// - Allows access to items in reverse order of their addition, similar to a stack data structure
// - Provides a structure for managing items in the order they were added, similar to a stack data structure


// ---------------- Important Properties -------------------
// - Count – Returns the total number of elements.
// - IsReadOnly – Checks whether the Stack is read-only.
// - IsSynchronized – Checks whether access to the Stack is synchronized.
// - SyncRoot – Gets an object that can be used to synchronize access.
// - Peek – Returns the object at the top of the Stack without removing it.
// - Pop – Removes and returns the object at the top of the Stack.
// - Push – Adds an object to the top of the Stack.
// - Clear – Removes all objects from the Stack.
// - Contains – Determines whether an element is in the Stack.
// - ToArray – Copies the Stack elements to a new array.


// -------------------------- Example Code -------------------
using System;
using System.Collections;

namespace CollectionsApplication {
    class Program {
        static void Main(string[] args) {
            Stack st = new Stack();

            st.Push('A');
            st.Push('M');
            st.Push('G');
            st.Push('W');

            Console.WriteLine("Current stack: ");
            foreach (char c in st) {
                Console.Write(c + " ");
            }
            Console.WriteLine();

            st.Push('V');
            st.Push('H');
            Console.WriteLine("The next poppable value in stack: {0}", st.Peek());
            Console.WriteLine("Current stack: ");

            foreach (char c in st) {
                Console.Write(c + " ");
            }

            Console.WriteLine();

            Console.WriteLine("Removing values ");
            st.Pop();
            st.Pop();
            st.Pop();

            Console.WriteLine("Current stack: ");
            foreach (char c in st) {
                Console.Write(c + " ");
            }
        }
    }
}
