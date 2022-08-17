using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
    public class FirstClass : IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight)
        {
            if (weight <= 2)
            {
                return distance * 0.035;
            } else if (weight <= 8)
            {
                return distance * 0.04;
            } else if (weight <= 15)
            {
                return distance * 0.047;
            } else if (weight <= 48)
            {
                return distance * 0.195;
            } else if (weight <= 128)
            {
                return distance * 0.45;
            } else if (weight > 128)
            {
                return distance * 0.5;
            } else
            {
                return 0;
            }
        }
    }
}
