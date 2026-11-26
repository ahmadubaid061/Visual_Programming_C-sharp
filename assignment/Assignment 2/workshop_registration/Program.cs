using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace workshop_registration
{
    public class WorkshopRegistration
    {
        private string name { get; set; }
        private int days { get; set; }
        private string type { get; set; }

        public WorkshopRegistration(string n, int d, string t)
        {
            name = n;
            days = d;
            type = t;
        }

        public string ParticipantName
        {
            get { return name; }
            set {
                if (value != null)
                {
                    name = value;
                }
                else
                {
                    throw new ArgumentException("Name cannot be empty!");
                }
            }
        }
        public string ParticipantType{
            get { return type; }
            set {type= value; }
        }

        public int Duration
        {
            get { return days; }
            set { days = (value >= 1 && value<=5) ? value : throw new ArgumentException("No of Days Should be between 1 and 5"); }
        }

        public double CalculateFee()
        {
            double fee = 0;
            // ----------------------if student or not
            if(type=="student")
            {
                fee = 1200;
            }
            else
            {
                fee = 2000;
            }
            // -----------------------if registration duration is >=2 or not
            if (days >= 2)
            {
                fee -=fee*0.15; //discout(15%)
            }
            return fee;
        }

        public void DisplayReciept()
        {
            
            Console.WriteLine(" Participant name : {0}\n Participant Type : {1}\n Workshop Duratoin : {2}\n Registratoin Fee : {3}", name, type, days, CalculateFee());
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("*****************Checking for a Student with more than 2 days! ******************\n");
            WorkshopRegistration w1 = new WorkshopRegistration("Ubaid", 3, "student");
            w1.DisplayReciept();

            Console.WriteLine("\n*****************Checking for an employee with less than 2 days! ******************\n");
            WorkshopRegistration w2 = new WorkshopRegistration("Bakhti", 1, "employee");
            w2.DisplayReciept();
        }
    }
}
