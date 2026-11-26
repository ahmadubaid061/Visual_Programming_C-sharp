using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace delivery_calculator
{
    public class Parcel
    {
        private string sender_name { get; set; }
        private double parcel_weight {  get; set; } 

        private string service_type {  get; set; }

        public Parcel(string n,double weight,string type)
        {
            sender_name= n;
            parcel_weight= weight;
            service_type= type;
        }

        public string SenderName
        {
            get { return sender_name; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("Name is Required");
                }
                else
                {
                    sender_name = value;
                }
            }
        }
        public double ParcelWeight
        {
            get{ return parcel_weight; }
            set { 
                
                    parcel_weight = value;  //the weight validation is in DeliveryCalculation method
                
            }
        }
        public string ServiceType
        {
            get { return service_type; }
            set
            {
                if (value == "regular" || value == "express")
                {
                    service_type = value;
                }
                else
                {
                    throw new ArgumentException("please type one of these as service type 'regular/express'");
                }
            }
        }

        //Delivery aamount calculation
        public double CalculateDeliveryFee()
        {
            if (parcel_weight <= 0)
                throw new ArgumentException("Parcel weight must be greater than zero.");

            if (parcel_weight > 20)
                throw new ArgumentException("Parcels heavier than 20 kg are rejected.");

            int totalKgs = (int)Math.Ceiling(parcel_weight);   // round up to whole kg

            double fee = 150 + (totalKgs - 1) * 70;           //for  first kg=70 + for additional kgs=150 

            if (service_type == "express")
            {
                fee += 200;                                     //for express service extra 200
            }
                
            return fee;
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Name of the sender: ");
            string name = Console.ReadLine();
            Console.Write("Enter Parcel Weight: ");
            double weight = double.Parse(Console.ReadLine());
            Console.Write("Enter Service Type (express or regular): ");
            string service_type=Console.ReadLine();
            Parcel parcel1 = new Parcel(name, weight, service_type);

            Console.WriteLine("\nCalculating Total Delivery Charges!\n");
            double TotalFee=parcel1.CalculateDeliveryFee();
            Console.WriteLine(" Sender name : {0}\n Parcel Weight : {1}\n Service Type : {2}\n Total Charges : {3}", name, weight, service_type, TotalFee);


        }
    }
}
