using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
    public class UPSNextDay : IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight)
        {
            return (weight * 0.075) * distance;
        }
    }
}
