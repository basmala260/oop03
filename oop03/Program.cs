using oop3;

namespace oop03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#region question1
            ///*
            // * overloading:the same name
            // *             different order,number,type of parameter
            // *             in the same classes
            // *             static
            // * override:the same name,parameter(signature)
            // *          different implementation
            // *          with inheritance
            // *          different class
            // *          dynamic
            // * 
            // */
            //#endregion

            //#region question2_th
            ///*static: method overloading,operator overloading,method hiding
            // *        complier(early)
            // *  dynamic:override
            // *          runtime(late)
            // * 
            // * 
            // */
            //#endregion

            //#region question3
            // /*
            //  * stop inheritance
            //  */
            //#endregion

            //#region question4_th
            ///*
            // * stop override 
            // */
            //#endregion

            //#region question5_th
            ///*
            // * sealed method can be overrided 
            // * any class inherits it can't override it
            // */
            //#endregion

            Drivers driver = new Drivers(1, "ahmed", "00000");
            DeliveryCenter center = new DeliveryCenter();
            center.driver = driver;
            DeliveryAddress address = new DeliveryAddress("alex", "eee", 2);
            StandardShipment standard = new StandardShipment("SH001", "Laptop",3,80,address);
            ExpressShipment express = new ExpressShipment("SH002", "mobile", 1, 60, address, 50);
            InternationalShipment international = new InternationalShipment("SH003", "laptop", 2, 90, address,
            "egypt", 20);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();

            HelperDriver.PrintShipmentDetails(standard);
            HelperDriver.PrintShipmentDetails(express);
            HelperDriver.PrintShipmentDetails(international);

            standard.update_weight(4);
            express.update_weight(4, 60);

            Shipment[] shi = { standard, express, international };
            for(int i=0;i<shi.Length;i++)
            {
                Console.WriteLine(shi[i]);
            }
            /*sealed class: inheritance from its parent
                            stop inheritance from class
              sealed method:override from its parent
                            prevent override from class

             */

        }
    }
}
