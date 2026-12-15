using System;

// Exceeding Requirements / Creativity Report:
// 1. Added an extra data field (_mood) on each Entry and a calculated word count (GetWordCount())
//    to help reduce the pressure of writing a long entry—even a short mood and a few words counts.
// 2. Implemented proper CSV escaping and parsing (ToCsvRow / FromCsvRow with quote escaping and
//    a CSV header) so saved files open cleanly in Excel without breaking on commas or quotes.

class Program
{
    static void Main(string[] args)
    {
        Journal journal = new Journal();
        Random random = new Random();

        string[] prompts =
        {
            "Who was the most interesting person I interacted with today?",
            "What was the best part of my day?",
            "How did I see the hand of the Lord in my life today?",
            "What was the strongest emotion I felt today?",
            "If I had one thing I could do over today, what would it be?",
            "What is one small win I had today that I don't want to forget?"
        };

        bool running = true;

        while (running)
        {
            Console.WriteLine("Please select one of the following choices:");
            Console.WriteLine("1. Write");
            Console.WriteLine("2. Display");
            Console.WriteLine("3. Load");
            Console.WriteLine("4. Save");
            Console.WriteLine("5. Quit");
            Console.Write("What would you like to do? ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    Entry newEntry = new Entry();
                    newEntry._date = DateTime.Now.ToShortDateString();
                    newEntry._prompt = prompts[random.Next(prompts.Length)];

                    Console.WriteLine(newEntry._prompt);
                    Console.Write("> ");
                    newEntry._entryLog = Console.ReadLine() ?? "";

                    Console.Write("Mood (optional, e.g., calm, tired, grateful): ");
                    newEntry._mood = Console.ReadLine() ?? "";

                    journal.AddEntry(newEntry);
                    Console.WriteLine("Entry added.\n");
                    break;

                case "2":
                    journal.DisplayAll();
                    break;

                case "3":
                    Console.Write("Enter filename to load (e.g., journal.csv): ");
                    string loadFile = Console.ReadLine()?.Trim() ?? "";
                    journal.LoadFromFile(loadFile);
                    Console.WriteLine();
                    break;

                case "4":
                    Console.Write("Enter filename to save (e.g., journal.csv): ");
                    string saveFile = Console.ReadLine()?.Trim() ?? "";
                    journal.SaveToFile(saveFile);
                    Console.WriteLine();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Please enter a number from 1 to 5.\n");
                    break;
            }
        }
    }
}
