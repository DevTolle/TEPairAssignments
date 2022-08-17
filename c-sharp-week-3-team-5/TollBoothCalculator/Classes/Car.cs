using System;
using System.Collections.Generic;
using System.Text;

namespace TollBoothCalculator.Classes
{
    public class Car : IVehicle
    {
        public bool HasTrailer { get; }

        public double TollRateWOTrailer { get; private set; } = 0.020;

        public int TollTrailerFee { get; private set; } = 1;
        
        public Car(bool hasTrailer)
            {
                this.HasTrailer = hasTrailer;
            }

        public double CalculateToll(int distance)
        {
            if (HasTrailer == false)
            {
                return distance * TollRateWOTrailer;
            } else
            {
                return (distance * TollRateWOTrailer) + TollTrailerFee;
            }
        }
    }
}
