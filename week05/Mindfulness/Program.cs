using System;
using System.Threading;

// EXCEEDING CORE REQUIREMENTS
// 1. Prompts and questions are never repeated until all of them have been used.
// 2. A fourth activity, GratitudeActivity, was added. It also derives from
//    Activity and reads back the user's entries one at a time.
// 3. The Menu class checks the input, so typing letters does not crash the program.

class Program
{
    static void Main(string[] args)
    {
        Menu menu = new Menu();
        int choice = 0;

        while (choice != 5)
        {
            choice = menu.GetUserChoice();

            if (choice == 1)
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
            }
            else if (choice == 2)
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
            }
            else if (choice == 3)
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
            }
            else if (choice == 4)
            {
                GratitudeActivity gratitude = new GratitudeActivity();
                gratitude.Run();
            }
            else if (choice != 5)
            {
                Console.WriteLine("Invalid option. Please enter a number from 1 to 5.");
                Thread.Sleep(1500);
            }
        }

        Console.Clear();
        Console.WriteLine("Thank you for taking time for yourself. Goodbye!");
    }
}