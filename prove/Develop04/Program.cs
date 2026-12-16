using System;
using System.Collections.Generic;

// creativity: 
// i added a simple session log so that every time the user completes an activity,
// the program keeps a count of how many times each activity was done during
// this session. when the user quits, a short summary of the session is shown.
//

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, int> sessionLog = new Dictionary<string, int>();
        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity activity = new BreathingActivity();
                activity.Run();
                AddToLog(sessionLog, activity.GetName());
            }
            else if (choice == "2")
            {
                ReflectionActivity activity = new ReflectionActivity();
                activity.Run();
                AddToLog(sessionLog, activity.GetName());
            }
            else if (choice == "3")
            {
                ListingActivity activity = new ListingActivity();
                activity.Run();
                AddToLog(sessionLog, activity.GetName());
            }
        }

        DisplaySessionLog(sessionLog);
    }

    static void AddToLog(Dictionary<string, int> log, string name)
    {
        if (log.ContainsKey(name))
        {
            log[name]++;
        }
        else
        {
            log[name] = 1;
        }
    }

    static void DisplaySessionLog(Dictionary<string, int> log)
    {
        Console.Clear();
        Console.WriteLine("Thank you for being mindful today!");
        Console.WriteLine();
        Console.WriteLine("Session Log:");

        if (log.Count == 0)
        {
            Console.WriteLine("  You did not complete any activities this session.");
        }
        else
        {
            foreach (KeyValuePair<string, int> entry in log)
            {
                Console.WriteLine($"  {entry.Key}: {entry.Value} time(s)");
            }
        }

        Console.WriteLine();
        Console.Write("Press enter to exit... ");
        Console.ReadLine();
    }
}