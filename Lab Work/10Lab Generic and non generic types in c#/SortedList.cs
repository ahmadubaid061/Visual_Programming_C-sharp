
// ------------------------- Sorted List ----------------------------
// Represents a collection Of key-and-value pairs sorted by keys
// Accessible by both key and index
// A combination Of an array and a hash table
// Allows access to items using either a key or an index
// If accessed by index, behaves like an ArrayList
// If accessed by key, behaves like a Hashtable
// Collection Of items is always sorted by the key value

// ---------------- Important Properties -------------------
// - Count – Returns the total number of elements.
// - IsReadOnly – Checks whether the SortedList is read-only.
// - IsFixedSize – Checks whether the SortedList has a fixed size.
// - IsSynchronized – Checks whether access to the SortedList is synchronized.
// - Keys – Returns a collection containing the keys in the SortedList.
// - Values – Returns a collection containing the values in the SortedList.
// - capacity – Returns the number of elements the SortedList can currently store without resizing.

// ---------------- Important Methods -------------------
// - Add – Adds an element with the specified key and value into the SortedList.
// - Clear – Removes all elements from the SortedList.
// - Contains – Determines whether the SortedList contains a specific key.
// - ContainsKey – Determines whether the SortedList contains a specific key.
// - ContainsValue – Determines whether the SortedList contains a specific value.
// - Remove – Removes the element with the specified key from the SortedList.
// - RemoveAt – Removes the element at the specified index of the SortedList.
// - GetByIndex – Gets the value at the specified index of the SortedList.
// - GetKey – Gets the key at the specified index of the SortedList.
// - IndexOfKey – Returns the index of a specific key in the SortedList.
//  - IndexOfValue – Returns the index of a specific value in the SortedList.

// -------------------------- Example Code -------------------
using System;
using System.Collections;

namespace CollectionsApplication {
    class Program {
        static void Main(string[] args) {
            SortedList sl = new SortedList();

            sl.Add("001", "Zara Ali");
            sl.Add("002", "Abida Rehman");
            sl.Add("003", "Joe Holzner");
            sl.Add("004", "Mausam Benazir Nur");
            sl.Add("005", "M. Amlan");
            sl.Add("006", "M. Arif");
            sl.Add("007", "Ritesh Saikia");

            if (sl.ContainsValue("Nuha Ali")) {
                Console.WriteLine("This student name is already in the list");
            } else {
                sl.Add("008", "Nuha Ali");
            }

            // get a collection of the keys.
            ICollection key = sl.Keys;

            foreach (string k in key) {
                Console.WriteLine(k + ": " + sl[k]);
            }
        }
    }
}
