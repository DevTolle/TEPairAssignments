using System;
using PostageCalculator.Classes;

namespace PostageCalculator
{
    public class Program
    {
        static void Main(string[] args)
        {   
            // Entering the weight of the package
            Console.Write("Please enter the weight of the package: ");
            string response = Console.ReadLine();
            double weight = double.Parse(response);
            Console.WriteLine();
            
            // Determining how heavy the package is
            Console.Write("(P)ounds or (O)unces? ");
            string response2 = Console.ReadLine();
            if (response2 == "P" || response2 == "p")
            { weight = weight * 16;}
            Console.WriteLine();

            // Asking for the distance that the package will travel
            Console.Write("What distance will it be traveling? ");
            string response3 = Console.ReadLine();
            int distance = int.Parse(response3);
            Console.WriteLine();

            // Declaring instances of classes so we can display to console good things :D
            FirstClass first = new FirstClass();
             double firstRate = first.CalculateRate(distance, weight);

            SecondClass second = new SecondClass();
            double secondRate = second.CalculateRate(distance, weight);

            ThirdClass third = new ThirdClass();
            double thirdRate = third.CalculateRate(distance, weight);

            FedEx fed = new FedEx();
            double fedRate = fed.CalculateRate(distance, weight);

            UPS4DayGround fourDay = new UPS4DayGround();
            double fourDayRate = fourDay.CalculateRate(distance, weight);

            UPS2DayBusiness twoDay = new UPS2DayBusiness();
            double twoDayRate = twoDay.CalculateRate(distance, weight);

            UPSNextDay nextDay = new UPSNextDay();
            double nextDayRate = nextDay.CalculateRate(distance, weight);

            // Listing the prices for each class of delivery by provider
            Console.WriteLine("Delivery Method                 $ cost");
            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Postal Service (1st Class)      ${0}", firstRate);
            Console.WriteLine("Postal Service (2nd Class)      ${0}", secondRate);
            Console.WriteLine("Postal Service (3rd Class)      ${0}", thirdRate);
            Console.WriteLine("FedEx                           ${0}", fedRate);
            Console.WriteLine("UPS (4-Day Ground)              ${0}", fourDayRate);
            Console.WriteLine("UPS (2-Day Business)            ${0}", twoDayRate);
            Console.WriteLine("UPS (Next Day)                  ${0}", nextDayRate);
        }
    }
}
