using System;
using System.Diagnostics;
using System.Globalization;

// Addtion: I made it so the program tracks the total amount of time an activity has been done for.

class Program
{
    static void Main(string[] args)
    {
        List<string> relfectingPrompts = ["Think of a time when you stood up for someone else.", "Think of a time when you did something really difficult.", "Think of a time when you helped someone in need.", "Think of a time when you did something truly selfless."];
        List<string> reflectingQuestions = ["Why was this experience meaningful to you?", "Have you ever done anything like this before?", "How did you get started?", "How did you feel when it was complete?", "What made this time different than other times when you were not as successful?", "What is your favorite thing about this experience?", "What could you learn from this experience that applies to other situations?", "What did you learn about yourself through this experience?", "How can you keep this experience in mind in the future?"];
        List<string> listingPrompts = ["Who are people that you appreciate?", "What are personal strengths of yours?", "Who are people that you have helped this week?", "When have you felt the Holy Ghost this month?", "Who are some of your personal heroes?"];

        BreathingActivity breathingActivity = new BreathingActivity("Breathing", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.", 30);
        ReflectingActivity reflectingActivity = new ReflectingActivity("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recongnize the power you have and how you can use it in other aspects of your life.", 0, relfectingPrompts, reflectingQuestions);
        ListingActivity listingActivity = new ListingActivity("Listing", "This asctivity will help you reflect on the good things in your life by having you list as many things as you possibly can in a certain area.", 0, listingPrompts);

        int menuOption = 0;

        while (menuOption != 4)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Start Breathing Activity");
            Console.WriteLine(" 2. Start Reflecting Activity");
            Console.WriteLine(" 3. Start Listing Activity");
            Console.WriteLine(" 4. Quit");
            Console.Write("Select a choice from the menu: ");
            menuOption = int.Parse(Console.ReadLine());
            if (menuOption == 4)
            {
                Console.WriteLine("Exiting program...");
            }
            else if (menuOption == 3)
            {
                listingActivity.Run();
            }
            else if (menuOption == 2)
            {
                reflectingActivity.Run();
            }
            else if (menuOption == 1)
            {
                breathingActivity.Run();
            }
            else
            {
                Console.WriteLine("Invalid Option, Try again.");
            }
        }
    }
}