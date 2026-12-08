using oop3;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop03
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("overrided");
        }
    }
}
