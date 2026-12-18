// --------------------- Hastable Class ---------------------
// The Hashtable class represents a collection Of key-and-value pairs organized
// based on the hash code of the key.
// It utilizes the key to access elements within the collection.
// Hash tables are employed when accessing elements using a key is necessary, and
// a useful key value can be identified.
// Each item in the hash table consists Of a key/value pair, with the key being the
// means of accessing items in the collection.

// ---------------- Hashtable important properties  -------------------
// - Count – Returns the total number of elements.
// - IsReadOnly – Checks whether the Hashtable is read-only.
// - IsFixedSize – Checks whether the Hashtable has a fixed size.
// - IsSynchronized – Checks whether access to the Hashtable is synchronized.
// - Keys – Returns a collection containing the keys in the Hashtable.
// - Values – Returns a collection containing the values in the Hashtable.


// ----------------- Important Methods -------------------
// - Add – Adds an element with the specified key and value into the Hashtable.
// - Clear – Removes all elements from the Hashtable.
// - Contains – Determines whether the Hashtable contains a specific key.
// - ContainsKey – Determines whether the Hashtable contains a specific key.
// - ContainsValue – Determines whether the Hashtable contains a specific value.
// - Remove – Removes the element with the specified key from the Hashtable.
// - TryGetValue – Gets the value associated with the specified key.
// - GetEnumerator – Returns an IDictionaryEnumerator for the Hashtable.
// - CopyTo – Copies the elements of the Hashtable to an array, starting at a particular index.
// - Clone – Creates a shallow copy of the Hashtable.
// - Equals – Determines whether the specified object is equal to the current object.
// - GetHashCode – Serves as the default hash function.


// -------------------------- Example Code -------------------

using System;
using System.Collections;

namespace CollectionsApplication
{
    class Program
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();

            ht.Add("001", "Zara Ali");
            ht.Add("002", "Abida Rehman");
            ht.Add("003", "Joe Holzner");
            ht.Add("004", "Mausam Benazir Nur");
            ht.Add("005", "M. Amlan");
            ht.Add("006", "M. Arif");
            ht.Add("007", "Ritesh Saikia");

            if (ht.ContainsValue("Nuha Ali"))
            {
                Console.WriteLine("This student name is already in the list");
            }
            else
            {
                ht.Add("008", "Nuha Ali");
            }

            // Get a collection of the keys.
            ICollection key = ht.Keys;

            foreach (string k in key)
            {
                Console.WriteLine(k + ": " + ht[k]);
            }

            Console.ReadKey();
        }
    }
}
