using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
    class ThirdClass : IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight)
        {
            if (weight <= 2)
            {
                return distance * 0.020;
            }
            else if (weight <= 8)
            {
                return distance * 0.0022;
            }
            else if (weight <= 15)
            {
                return distance * 0.0024;
            }
            else if (weight <= 48)
            {
                return distance * 0.0150;
            }
            else if (weight <= 128)
            {
                return distance * 0.0160;
            }
            else if (weight > 128)
            {
                return distance * 0.0170;
            }
            else
            {
                return 0;
            }
        }
    }
}
