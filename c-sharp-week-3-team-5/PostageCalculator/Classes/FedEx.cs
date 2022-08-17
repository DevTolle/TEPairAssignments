using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
   public class FedEx : IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight)
        {
            double rate = 20;
            if (distance > 500)
            {
                rate += 5;
            }
            if (weight > 48)
            {
                rate += 3;
            }
            return rate;
        }
    }
}
