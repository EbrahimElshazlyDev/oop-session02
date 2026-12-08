using C_Assiginment2oop.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assiginment2oop.Smart_Delivery_Management_System
{
    internal class DeliveryCenter
    {
        #region Fields
        private Shipment[] shipments;
        private int size;
        #endregion


        #region Prop
        public string CenterName {get; set; }
        public int Size { get; }
        public DeliveryCenter(int size)
        {
            Size = size;
            shipments = new Shipment[size];

        }
        public Shipment this[int position]
        {
            get { return shipments[position]; }
            set
            {
                if (position >= 0 && position < size)
                {
                    shipments[position] = value;
                }
            }
        }
        public Shipment this[string trakingcode]
        {
            get
            {
                for (int i = 0; i < size; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trakingcode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
            set
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments != null && shipments[i].TrackingCode == trakingcode)
                    {
                        shipments[i] = value;
                        break;
                    }
                }
            }


        }

        #endregion

        #region Method
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }

            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < size; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].printShipmentDetails();
                }
            }
        }

        internal bool RemoveShipment(string removeCode)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
