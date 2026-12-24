// ---------------- ArrayList Class ---------------

//- Represents an ordered collection of objects
//-Can be indexed individually
//Page 9 of
//- Alternative to an array
//- Allows adding and removing items from a list at a specified position using an index
//Array resizes itself automatically
//Supports dynamic memory allocation
//Enables adding, searching, and sorting items in the list

// ---------------- Example Code -------------------


using System;
using System.Collections;

namespace CollectionApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList al = new ArrayList();

            Console.WriteLine("Adding some numbers:");

            al.Add(45);
            al.Add(78);
            al.Add(33);
            al.Add(56);
            al.Add(12);
            al.Add(23);
            al.Add(9);

            Console.WriteLine("Capacity: {0}", al.Capacity);
            Console.WriteLine("Count: {0}", al.Count);

            Console.Write("Content: ");

            foreach (int i in al)
            {
                Console.Write(i + " ");
            }

            Console.WriteLine();

            Console.Write("Sorted: ");

            al.Sort();

            foreach (int i in al)
            {
                Console.Write(i + " ");
            }

            Console.WriteLine();

            Console.ReadKey();
        }
    }
}

// ---------------- ArrayList important properties  -------------------
// - Count – Returns the total number of elements.
// - Capacity – Returns the number of elements the ArrayList can currently store without resizing.
// - IsReadOnly – Checks whether the ArrayList is read-only.
// - IsFixedSize – Checks whether the ArrayList has a fixed size.
// - IsSynchronized – Checks whether access to the ArrayList is synchronized.
// - SyncRoot – Gets an object that can be used to synchronize access.


// ---------------- ArrayList important methods  -------------------
// - Add – Adds an object to the end of the ArrayList.
// - Insert – Inserts an element into the ArrayList at the specified index.
// - Remove – Removes the first occurrence of a specific object from the ArrayList.
// - RemoveAt – Removes the element at the specified index of the ArrayList.
// - Clear – Removes all elements from the ArrayList.
// - Contains – Determines whether an element is in the ArrayList.
// - IndexOf – Returns the index of the first occurrence of a specific item in the ArrayList.
// - Sort – Sorts the elements in the entire ArrayList.
// - Reverse – Reverses the order of the elements in the ArrayList.
// - ToArray – Copies the elements of the ArrayList to a new array.
// - TrimToSize – Sets the capacity to the actual number of elements in the ArrayList.
// - GetRange – Returns a range of elements from the ArrayList.
// - SetRange – Copies the elements of a collection to the ArrayList, starting at a specified index.
// - Clone – Creates a shallow copy of the ArrayList.
// - CopyTo – Copies the elements of the ArrayList to a specified array, starting at a particular index.
// - ForEach – Performs the specified action on each element of the ArrayList.
// - ToString – Returns a string that represents the current object.
// - Equals – Determines whether the specified object is equal to the current object.
// - GetHashCode – Serves as the default hash function.
// - GetEnumerator – Returns an enumerator that iterates through the ArrayList.