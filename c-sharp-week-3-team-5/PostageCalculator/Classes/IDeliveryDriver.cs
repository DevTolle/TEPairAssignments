using System;
using System.Collections.Generic;
using System.Text;

namespace PostageCalculator.Classes
{
    public interface IDeliveryDriver
    {
        public double CalculateRate(int distance, double weight);
    }
}
