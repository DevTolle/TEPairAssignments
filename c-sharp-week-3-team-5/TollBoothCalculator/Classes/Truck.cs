using System;
using System.Collections.Generic;
using System.Text;

namespace TollBoothCalculator.Classes
{
    class Truck : IVehicle
    {
        public int NumberOfAxles { get; }

        public Truck(int numberOfAxles)
        {
            this.NumberOfAxles = numberOfAxles;
        }

        public double CalculateToll(int distance)
        {
            if (NumberOfAxles == 4 )
            {
                return distance * 0.040;

            } else if (NumberOfAxles == 6)
            {
                return distance * 0.045;

            } else if (NumberOfAxles >=  8)
            {
                return distance * 0.048;
            } else
            {
                return 0;
            }
        }

    }
}
