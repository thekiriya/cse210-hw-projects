using System;
using System.Collections.Generic;

// ============================================================================
// The program keeps a small hardcoded library of three scriptures and picks
// one at random each time it runs, so the user isn't always memorizing the
// same passage.
// ============================================================================
class Program
{
    static void Main(string[] args)
    {
        Scripture scripture = PickRandomScripture();

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();

            if (scripture.IsCompletelyHidden())
            {
                Console.WriteLine("All words hidden. Nice work!");
                break;
            }

            Console.Write("Press Enter to hide a word, or type 'quit' to exit: ");
            string input = Console.ReadLine();

            if (input != null && input.Trim().ToLower() == "quit")
            {
                break;
            }

            scripture.HideRandomWord();
        }
    }

    // Small hardcoded library, picked at random each run.
    private static Scripture PickRandomScripture()
    {
        List<Scripture> library = new List<Scripture>
        {
            new Scripture(
                new Reference("John", 3, 16),
                "For God so loved the world that he gave his only begotten Son that whosoever believeth in him should not perish but have everlasting life."),
            new Scripture(
                new Reference("Proverbs", 3, 5, 6),
                "Trust in the Lord with all thine heart and lean not unto thine own understanding. In all thy ways acknowledge him and he shall direct thy paths."),
            new Scripture(
                new Reference("Mosiah", 2, 17),
                "And behold I tell you these things that ye may learn wisdom that ye may learn that when ye are in the service of your fellow beings ye are only in the service of your God.")
        };

        Random random = new Random();
        return library[random.Next(library.Count)];
    }
}