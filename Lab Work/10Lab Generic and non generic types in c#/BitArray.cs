// ------------------ BitArray classes ------------------
// Manages a compact array of bit values, represented as Booleans
// True indicates the bit is on (1), and false indicates the bit is Off (O)
// Utilized when the number of bits is not known in advance
// Access items using an integer index, starting from zero
// Provides a flexible way to store and manipulate bits in a collection

// ---------------- Important Properties -------------------
// - Count – Returns the total number of elements.
// - IsReadOnly – Checks whether the BitArray is read-only.
// - item – Gets or sets the value of the bit at the specified index.
// - Length – Gets or sets the number of elements in the BitArray.
// - IsSynchronized – Checks whether access to the BitArray is synchronized.

// ---------------- Important Methods -------------------
// - And – Performs a bitwise AND operation on the current BitArray and the specified Bit
// Array, modifying the current BitArray.
// - Or – Performs a bitwise OR operation on the current BitArray and the specified Bit
// Array, modifying the current BitArray.
// - Xor – Performs a bitwise XOR operation on the current BitArray and the specified Bit
// Array, modifying the current BitArray.
// - Not – Inverts the value of each bit in the current BitArray, modifying the current BitArray.
// - Get – Gets the value of the bit at the specified index.
// - Set – Sets the value of the bit at the specified index.
// - SetAll – Sets all bits in the current BitArray to the specified value.
// - Clone – Creates a shallow copy of the BitArray.

// -------------------------- Example Code -------------------
using System;
using System.Collections;

namespace CollectionsApplication {
    class Program {
        static void Main(string[] args) {
            //creating two bit arrays of size 8
            BitArray ba1 = new BitArray(8);
            BitArray ba2 = new BitArray(8);

            byte[] a = { 60 };
            byte[] b = { 13 };

            //storing the values 60, and 13 into the bit arrays
            ba1 = new BitArray(a);
            ba2 = new BitArray(b);

            //content of ba1
            Console.WriteLine("Bit array ba1: 60");

            for (int i = 0; i < ba1.Count; i++) {
                Console.Write("{0, -6} ", ba1[i]);
            }
            Console.WriteLine();

            //content of ba2
            Console.WriteLine("Bit array ba2: 13");

            for (int i = 0; i < ba2.Count; i++) {
                Console.Write("{0, -6} ", ba2[i]);
            }
            Console.WriteLine();
            BitArray ba3 = new BitArray(8);
            ba3 = ba1.And(ba2);

            //content of ba3
            Console.WriteLine("Bit array ba3 after AND operation: 12");

            for (int i = 0; i < ba3.Count; i++) {
                Console.Write("{0, -6} ", ba3[i]);
            }
            Console.WriteLine();
            ba3 = ba1.Or(ba2);

            //content of ba3
            Console.WriteLine("Bit array ba3 after OR operation: 61");

            for (int i = 0; i < ba3.Count; i++) {
                Console.Write("{0, -6} ", ba3[i]);
            }
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}
