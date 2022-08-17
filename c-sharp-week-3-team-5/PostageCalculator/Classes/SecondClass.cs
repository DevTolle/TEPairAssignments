using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
    class SecondClass : IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight)
        {
            if (weight <= 2)
            {
                return distance * 0.0035;
            }
            else if (weight <= 8)
            {
                return distance * 0.004;
            }
            else if (weight <= 15)
            {
                return distance * 0.0047;
            }
            else if (weight <= 48)
            {
                return distance * 0.0195;
            }
            else if (weight <= 128)
            {
                return distance * 0.045;
            }
            else if (weight > 128)
            {
                return distance * 0.05;
            }
            else
            {
                return 0;
            }
        }
    }
}
