using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    public class LibraryLoan
    {
        private string Studentname;
        private string category { get; set; }
        private int latedays { get; set; }

        private bool membership_status { get; set; }

       public LibraryLoan(string studentname, string category, int latedays, bool membership_status)
        {
            this.Studentname = studentname;
            this.category = category;
            this.latedays = latedays;
            this.membership_status = membership_status;
        }

        //getter setter for category
        public string Category
        {
            get { return category; }
            set { 
                if(value == "standard" || value == "reference" )
                {
                    category = value;
                }
                else
                {
                    throw new ArgumentException("Invalid category. Please choose 'standard' or 'reference'.");
                }
             }
        }
        //getter setter for late days
        public int Days
        {
            get { return latedays; }
            set
            {
                if (value > 0)
                {
                    latedays = value;
                }
                else
                {
                    throw new ArgumentException("Invalid number of days. Please enter a positive integer.");
                }
            }
        }
        //getter setter for membership_status
        public bool MembershipStatus
        {
            get { return membership_status; }
            set {
                if(value == true || value == false)
                {
                    membership_status = value;
                }
                else
                {
                    throw new ArgumentException("Invalid membership status. Please enter true or false.");
                }
             }
        }

        public double CalculateFine()
        {
            double fine = 0;
            if (category == "standard")
            {
                if (membership_status)
                {
                    fine = 20 * latedays * 0.8; //20% discount for members
                }
                else
                {
                    fine = 20 * latedays; // No discount for non-members
                }
            }
            else if (category == "reference")
            {
                if (membership_status)
                {
                    fine = 35 * latedays * 0.8; //20% discount for members
                }
                else
                {
                    fine = 35 * latedays; // No discount for non-members
                }
            }

            //now checking if the fine exceeds 400
            if(fine > 400)
            {
                fine = 400; //fine cannot be more than 400
            };

            return fine;
        }

        //Display method to show the details of the loan
        public void Display()
        {
            Console.WriteLine("Student Name: " + Studentname);
            Console.WriteLine("Category: " + category);
            Console.WriteLine("Late Days: " + latedays);
            Console.WriteLine("Membership Status: " + membership_status);
            Console.WriteLine("Fine Amount: " + CalculateFine());
        }
    }





    internal class Program
    {
        static void Main(string[] args)
        {
            //taking input from user
            Console.WriteLine("Enter Student Name: ");
            string studentname = Console.ReadLine();
            Console.WriteLine("Enter Book Category (standard/reference): ");
            string category = Console.ReadLine();
            Console.WriteLine("Enter Late Days: ");
            int latedays = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Membership Status (true/false): ");
            bool membership_status = Convert.ToBoolean(Console.ReadLine());
            //creating object of LibraryLoan class
            LibraryLoan loan = new LibraryLoan(studentname, category, latedays, membership_status);
            //displaying the details of the loan
            loan.Display();

        }
    }
}
