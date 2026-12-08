using C_Assiginment2oop.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assiginment2oop.ClassesShipment.Q.Shipment
{
    internal class Shipment
    {
        #region Attribuites

        private string trakingcode;
        private string description;
        private decimal weight;
        private decimal deliveryfee;
        #endregion

        #region Ctor
        public Shipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
        {
            TrackingCode = trakingcode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryfee;
            Destination = destination;
            
        }
        #endregion

        #region prop
        public string TrackingCode
        {
            get { return trakingcode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    trakingcode = value;
                }
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }
        public  decimal DeliveryFee
        {
            get { return deliveryfee; }
            set
            {
                deliveryfee = value > 0 ? value : deliveryfee;
            }
        }
        public DeliveryAddress Destination { get; set; } 
        #endregion

        #region Methods
        public virtual decimal CalculateDeliveryCost()
        {
            return deliveryfee + weight * 5;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryfee = newFee;
        }

        public void printShipmentDetails()
        {
            Console.WriteLine($"Tracking Code: {trakingcode}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"Weight: {weight} kg");
            Console.WriteLine($"Delivery Fee: ${deliveryfee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Total Delivery Cost: ${CalculateDeliveryCost()}");
        } 
        #endregion

    }
}
