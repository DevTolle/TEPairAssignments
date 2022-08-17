using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
    public class UPS2DayBusiness : IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight)
        {
            return ((weight * 0.050) * distance);
        }
    }
}
