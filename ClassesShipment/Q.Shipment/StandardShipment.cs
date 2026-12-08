using C_Assiginment2oop.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assiginment2oop.ClassesShipment.Q.Shipment
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trakingcode,string description, decimal weight, decimal deliveryfee,DeliveryAddress destination):base(trakingcode, description, weight, deliveryfee,destination)
        {
        
        }

    }
}

