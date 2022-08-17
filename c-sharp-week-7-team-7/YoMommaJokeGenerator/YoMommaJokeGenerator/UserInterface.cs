using System;
using System.Collections.Generic;
using System.Text;
using YoMommaJokeGenerator.ApiHelper;

namespace YoMommaJokeGenerator
{
    public class UserInterface
    {
        public YoMommaAPI yoMomma = new YoMommaAPI();
        public void RunMainMenu()
        {
            Console.WriteLine(@" ___    ___  ________          _____ ______       ________      _____ ______       _____ ______       ________     
 |\  \  /  /||\   __  \        |\   _ \  _   \    |\   __  \    |\   _ \  _   \    |\   _ \  _   \    |\   __  \    
 \ \  \/  / /\ \  \|\  \       \ \  \\\__\ \  \   \ \  \|\  \   \ \  \\\__\ \  \   \ \  \\\__\ \  \   \ \  \|\  \   
  \ \    / /  \ \  \\\  \       \ \  \\|__| \  \   \ \  \\\  \   \ \  \\|__| \  \   \ \  \\|__| \  \   \ \   __  \  
   \/  /  /    \ \  \\\  \       \ \  \    \ \  \   \ \  \\\  \   \ \  \    \ \  \   \ \  \    \ \  \   \ \  \ \  \ 
 __/  / /       \ \_______\       \ \__\    \ \__\   \ \_______\   \ \__\    \ \__\   \ \__\    \ \__\   \ \__\ \__\
|\___/ /         \|_______|        \|__|     \|__|    \|_______|    \|__|     \|__|    \|__|     \|__|    \|__|\|__|
\|___|/                                                                                                             ");
            Console.WriteLine();
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("Hello, Welcome to the Yo Momma Generator!");
                Console.WriteLine("Please Select from the following options");
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("1. Generate Yo Momma Joke");
                Console.WriteLine("2. Quit");
                Console.Write("What would you like to do? ");
                string userResponse = Console.ReadLine();
                Console.WriteLine();
                int translation = int.Parse(userResponse);
                switch (translation)
                {
                    case 1:
                        YoMommaJoke joke = yoMomma.GetJoke();
                        Console.WriteLine(joke.Joke);
                        Console.WriteLine();
                    break;
                    case 2:
                        isRunning = false;
                    break;
                }
            }
        }
    }
}
