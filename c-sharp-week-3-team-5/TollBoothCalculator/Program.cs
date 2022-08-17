using System;
using System.Collections.Generic;
using TollBoothCalculator.Classes;
namespace TollBoothCalculator
{
    public class Program
    {
        static void Main(string[] args)
        {
            Random randomNumber = new Random();
               
            int random1 = randomNumber.Next(10, 241);
            
            int random2 = randomNumber.Next(10, 241);
            
            int random3 = randomNumber.Next(10, 241);
            
            int random4 = randomNumber.Next(10, 241);
            
            int random5 = randomNumber.Next(10, 241);

            int random6 = randomNumber.Next(10, 241);

            int totalRandom = random1 + random2 + random3 + random4 + random5 + random6;

            List<IVehicle> Vehicles = new List<IVehicle>();
            Car carWOTrailer = new Car(false);
            Vehicles.Add(carWOTrailer);

            Car carWTrailer = new Car(true);
            Vehicles.Add(carWTrailer);

            Truck fourAxles = new Truck(4);
            Vehicles.Add(fourAxles);

            Truck sixAxles = new Truck(6);
            Vehicles.Add(sixAxles);

            Truck eightAxles = new Truck(8);
            Vehicles.Add(eightAxles);




            Console.WriteLine("Vehicle            Distance Traveled      Toll $");
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Car                " + random1 + "                    $" + carWOTrailer.CalculateToll(random1));
            Console.WriteLine("Car (with trailer) " + random2 + "                    $" + carWTrailer.CalculateToll(random2));
            Console.WriteLine("Tank               " + random3 + "                    $" + "0");
            Console.WriteLine("Truck (4 axels)    " + random4 + "                    $" + fourAxles.CalculateToll(random4));
            Console.WriteLine("Truck (6 axels)    " + random5 + "                    $" + sixAxles.CalculateToll(random5));
            Console.WriteLine("Truck (8 axels)    " + random6 + "                    $" + eightAxles.CalculateToll(random6));
            Console.WriteLine("");
            Console.WriteLine("Total Miles Traveled: " + totalRandom);
            Console.WriteLine("Total Tollbooth Revenue $" + (carWOTrailer.CalculateToll(random1) + carWTrailer.CalculateToll(random2) + fourAxles.CalculateToll(random4) + sixAxles.CalculateToll(random5) + eightAxles.CalculateToll(random6)));

        }
    }
}
