using System;
using System.Collections.Generic;
using System.Text;

namespace TollBoothCalculator.Classes
{
    interface IVehicle
    {
        public double CalculateToll(int distance);
    }
}
