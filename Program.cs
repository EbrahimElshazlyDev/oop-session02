using C_Assiginment2oop.ClassesShipment.Q.Shipment;
using C_Assiginment2oop.Smart_Delivery_Management_System;         
using C_Assiginment2oop.Smart_Delivery_Management_System;
using C_Assiginment2oop.ClassesShipment.Q.Shipment;

namespace C_Assiginment2oop
    {
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q.1
            #region Q.1.A
            // A class is a reference type, while a struct is a value type.
            #region Q.1.b
            //Classes are more suitable for large applications because they support inheritance and polymorphism,
            //allow code reusability,
            //and make it easier to manage complex objects and relationships. They also allow multiple variables to
            //refer to the same object instead of creating separate copies.
            #endregion
            #endregion 
            #endregion




            // 1. Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter(20);

            // 2. Read Center Name
            Console.Write("Enter Center Name: ");
            center.CenterName = Console.ReadLine() ?? "";

            // 3. Read Standard Shipment Data
            Console.WriteLine("\n--- Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string tracking1 = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description1 = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal fee1 = decimal.Parse(Console.ReadLine()!);

            Console.Write("City: ");
            string city1 = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street1 = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int number1 = int.Parse(Console.ReadLine()!);

            DeliveryAddress address1 =
                new DeliveryAddress(city1, street1, number1);

            StandardShipment standard =
                new StandardShipment(
                    tracking1, description1, weight1, fee1, address1);


            // 4. Read Express Shipment Data
            Console.WriteLine("\n--- Express Shipment ---");

            Console.Write("Tracking Code: ");
            string tracking2 = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description2 = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine()!);

            Console.Write("City: ");
            string city2 = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street2 = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int number2 = int.Parse(Console.ReadLine()!);

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine()!);

            DeliveryAddress address2 =
                new DeliveryAddress(city2, street2, number2);

            ExpressShipment express =
                new ExpressShipment(
                    tracking2, description2, weight2,
                    fee2, address2, extraFee);


            // 5. Read International Shipment Data
            Console.WriteLine("\n--- International Shipment ---");

            Console.Write("Tracking Code: ");
            string tracking3 = Console.ReadLine() ?? "";

            Console.Write("Description: ");
            string description3 = Console.ReadLine() ?? "";

            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine()!);

            Console.Write("Delivery Fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine()!);

            Console.Write("City: ");
            string city3 = Console.ReadLine() ?? "";

            Console.Write("Street: ");
            string street3 = Console.ReadLine() ?? "";

            Console.Write("Building Number: ");
            int number3 = int.Parse(Console.ReadLine()!);

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? "";

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine()!);

            DeliveryAddress address3 =
                new DeliveryAddress(city3, street3, number3);

            InternationalShipment international =
                new InternationalShipment(
                    tracking3, description3, weight3,
                    fee3, address3, country, customsFee);


            // 6. Add Shipments to DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 7. Print All Shipments
            Console.WriteLine("\n===== All Shipments =====");
            center.PrintAllShipments();


            // 8. Search Shipment using Tracking Code Indexer
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";

            Shipment searchedShipment = center[searchCode];

            if (searchedShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                searchedShipment.printShipmentDetails();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 9. Remove Shipment using Tracking Code
            Console.Write("Enter Tracking Code to Remove: ");

            string removeCode = Console.ReadLine();

            bool result = center.RemoveShipment(removeCode);

            if (result)
            {
                Console.WriteLine("Shipment Removed Successfully");
            }
            else
            {
                Console.WriteLine("Shipment Not Found");
            }


            // 10. Print Remaining Shipments
            Console.WriteLine("\n===== Remaining Shipments =====");
            center.PrintAllShipments();
        }
    }
}





