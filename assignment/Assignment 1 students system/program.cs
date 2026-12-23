using System;
using System.Linq;

namespace Assignment01
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] names = { "Akbar", "Ahmed", "Ali" };
            int[] ages = { 19, 20, 20 };
            int[] semesters = { 3, 5, 4 };

            // Multidimensional (rectangular) array
            string[,] subjectsMulti =
            {
                { "Visual Programming", "Computer Networks", "AI" },
                { "Data Structures",    "Databases",         "Machine Learning" },
                { "Software Engineering", "Cyber Ethics",    "Visual Programming" }
            };

            // Jagged array (built from the same data)
            string[][] subjectsJagged = new string[3][];
            for (int i = 0; i < 3; i++)
            {
                subjectsJagged[i] = new string[subjectsMulti.GetLength(1)];
                for (int j = 0; j < subjectsMulti.GetLength(1); j++)
                    subjectsJagged[i][j] = subjectsMulti[i, j];
            }

            // ---------------------------------------------------------
            // Q2) Print data w.r.t. the arrays implemented
            // ---------------------------------------------------------
            // Console.WriteLine("===== Q2: Original data (Multidimensional array) =====");
            // Console.WriteLine("{0,-8}{1,-5}{2,-10}{3}", "Name", "Age", "Semester", "Subjects");
            // for (int i = 0; i < names.Length; i++)
            // {
            //     Console.Write("{0,-8}{1,-5}{2,-10}", names[i], ages[i], semesters[i]);
            //     for (int j = 0; j < subjectsMulti.GetLength(1); j++)
            //         Console.Write(subjectsMulti[i, j] + (j < subjectsMulti.GetLength(1) - 1 ? ", " : ""));
            //     Console.WriteLine();
            // }

            // Console.WriteLine("\n===== Q2: Original data (Jagged array) =====");
            // PrintJagged(names, ages, semesters, subjectsJagged);

            // ---------------------------------------------------------
            // Q3) Update semesters to (4, 6, 5) and apply the rule
            // ---------------------------------------------------------
            semesters = new int[] { 4, 6, 5 };   // Akbar = 4, Ahmed = 6, Ali = 5

            for (int i = 0; i < semesters.Length; i++)
            {
                if (semesters[i] < 5)
                {
                    // Drop "Software Engineering" and "Data Structures".
                    // Jagged array lets the row shrink to a new length.
                    subjectsJagged[i] = subjectsJagged[i]
                        .Where(s => s != "Software Engineering" && s != "Data Structures")
                        .ToArray();
                }
            }

            // // ---------------------------------------------------------
            // // Q4) Final array transformation
            // // ---------------------------------------------------------
            Console.WriteLine("\n===== Q4: Final values after update (Jagged array) =====");
            PrintJagged(names, ages, semesters, subjectsJagged);

            Console.WriteLine("\nRow lengths after transformation:");
            for (int i = 0; i < subjectsJagged.Length; i++)
                Console.WriteLine("{0}: {1} subjects", names[i], subjectsJagged[i].Length);

            Console.ReadKey();
        }

        static void PrintJagged(string[] names, int[] ages, int[] semesters, string[][] subjects)
        {
            Console.WriteLine("{0,-8}{1,-5}{2,-10}{3}", "Name", "Age", "Semester", "Subjects");
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine("{0,-8}{1,-5}{2,-10}{3}",
                    names[i], ages[i], semesters[i], string.Join(", ", subjects[i]));
            }
        }
    }
}