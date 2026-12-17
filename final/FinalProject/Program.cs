using System;
using System.Collections.Generic;

namespace PlantWateringTracker
{
    internal class Program
    {
        /*
         * =========================================================================
         * CREATIVITY & DESIGN NOTES:
         * 1. Smart Due-Date & Overdue Tracking: Instead of only storing a static
         *    interval, Plant calculates NextWateringDate, DaysUntilWatering, and
         *    IsWateringDue so users see whether a plant is due today, upcoming,
         *    or overdue by X days.
         * 2. "Water All Due Today" Batch Action: Garden can filter plants that need
         *    watering right now and water them in one step, which saves time when
         *    caring for multiple plants at once.
         * 3. Defensive Input & Validation: Properties clamp invalid intervals (like
         *    0 or negative days) to at least 1 day, trim whitespace, and handle
         *    case-insensitive plant lookups without crashing.
         * 4. Pre-Seeded Starter Garden + Interactive Menu: Launches with realistic
         *    indoor and outdoor examples already loaded so you can test features
         *    immediately, while still letting you add, water, or remove plants.
         * =========================================================================
         */

        private static void Main()
        {
            Garden myGarden = new Garden("Sunny windowsill & Patio");
            SeedSamplePlants(myGarden);

            bool running = true;
            while (running)
            {
                PrintMenu(myGarden);
                string choice = (Console.ReadLine() ?? string.Empty).Trim();

                switch (choice)
                {
                    case "1":
                        myGarden.DisplayAllPlants();
                        break;
                    case "2":
                        ShowWateringChecklist(myGarden);
                        break;
                    case "3":
                        WaterSinglePlant(myGarden);
                        break;
                    case "4":
                        WaterAllDuePlants(myGarden);
                        break;
                    case "5":
                        AddNewPlant(myGarden);
                        break;
                    case "6":
                        RemovePlant(myGarden);
                        break;
                    case "7":
                        running = false;
                        Console.WriteLine("Happy planting! Goodbye.");
                        break;
                    default:
                        Console.WriteLine("Please enter a number between 1 and 7.");
                        break;
                }
            }
        }

        private static void SeedSamplePlants(Garden garden)
        {
            garden.AddPlant(new IndoorPlant(
                name: "Fernie",
                species: "Boston Fern",
                wateringIntervalDays: 3,
                roomLocation: "Bathroom",
                needsMistOrHumidity: true,
                lastWateredDate: DateTime.Today.AddDays(-3))); // Due today

            garden.AddPlant(new IndoorPlant(
                name: "Spike",
                species: "Snake Plant",
                wateringIntervalDays: 14,
                roomLocation: "Desk Corner",
                needsMistOrHumidity: false,
                lastWateredDate: DateTime.Today.AddDays(-5))); // Due in 9 days

            garden.AddPlant(new OutdoorPlant(
                name: "Sunny",
                species: "Cherry Tomato",
                wateringIntervalDays: 2,
                sunExposure: "Full Sun",
                sensitiveToFrost: true,
                lastWateredDate: DateTime.Today.AddDays(-3))); // Overdue by 1 day

            garden.AddPlant(new OutdoorPlant(
                name: "Rosemary",
                species: "Salvia rosmarinus",
                wateringIntervalDays: 7,
                sunExposure: "Full Sun",
                sensitiveToFrost: false,
                lastWateredDate: DateTime.Today.AddDays(-2))); // Due in 5 days
        }

        private static void PrintMenu(Garden garden)
        {
            int dueCount = garden.GetPlantsNeedingWater().Count;
            Console.WriteLine("\n----------------------------------------");
            Console.WriteLine($"Plant Watering Tracker | Plants needing water: {dueCount}");
            Console.WriteLine("1. View all plants & care instructions");
            Console.WriteLine("2. View plants due or overdue for watering");
            Console.WriteLine("3. Water a specific plant");
            Console.WriteLine("4. Water ALL due/overdue plants");
            Console.WriteLine("5. Add a new indoor or outdoor plant");
            Console.WriteLine("6. Remove a plant");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option (1-7): ");
        }

        private static void ShowWateringChecklist(Garden garden)
        {
            List<Plant> duePlants = garden.GetPlantsNeedingWater();
            Console.WriteLine("\n--- Watering Checklist ---");

            if (duePlants.Count == 0)
            {
                Console.WriteLine("All caught up! No plants need watering today.");
                return;
            }

            foreach (Plant plant in duePlants)
            {
                plant.DisplayCareInfo();
            }
        }

        private static void WaterSinglePlant(Garden garden)
        {
            Console.Write("Enter the plant's name to water: ");
            string name = Console.ReadLine() ?? string.Empty;

            Plant? plant = garden.FindPlantByName(name);
            if (plant == null)
            {
                Console.WriteLine($"Could not find a plant named '{name}'.");
                return;
            }

            plant.WaterNow();
            Console.WriteLine($"Watered '{plant.Name}'! Next watering on {plant.NextWateringDate:MMM dd, yyyy}.");
        }

        private static void WaterAllDuePlants(Garden garden)
        {
            List<Plant> duePlants = garden.GetPlantsNeedingWater();
            if (duePlants.Count == 0)
            {
                Console.WriteLine("No plants are due or overdue right now.");
                return;
            }

            foreach (Plant plant in duePlants)
            {
                plant.WaterNow();
                Console.WriteLine($"Watered '{plant.Name}' (next due {plant.NextWateringDate:MMM dd}).");
            }
        }

        private static void AddNewPlant(Garden garden)
        {
            Console.Write("Is this an (I)ndoor or (O)utdoor plant? ");
            string typeChoice = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            Console.Write("Plant nickname/name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Species: ");
            string species = Console.ReadLine() ?? string.Empty;

            int interval = ReadPositiveInt("Watering interval in days: ", fallback: 7);

            if (typeChoice == "O" || typeChoice == "OUTDOOR")
            {
                Console.Write("Sun exposure (e.g., Full Sun, Partial Shade): ");
                string sun = Console.ReadLine() ?? string.Empty;

                bool frostSensitive = ReadYesNo("Is it sensitive to frost? (y/n): ");
                garden.AddPlant(new OutdoorPlant(name, species, interval, sun, frostSensitive));
            }
            else
            {
                Console.Write("Room location (e.g., Bedroom, Kitchen): ");
                string room = Console.ReadLine() ?? string.Empty;

                bool needsMist = ReadYesNo("Does it need misting or extra humidity? (y/n): ");
                garden.AddPlant(new IndoorPlant(name, species, interval, room, needsMist));
            }
        }

        private static void RemovePlant(Garden garden)
        {
            Console.Write("Enter the plant's name to remove: ");
            string name = Console.ReadLine() ?? string.Empty;

            if (!garden.RemovePlantByName(name))
            {
                Console.WriteLine($"No plant found with the name '{name}'.");
            }
        }

        private static int ReadPositiveInt(string prompt, int fallback)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;
            if (int.TryParse(input.Trim(), out int value) && value >= 1)
            {
                return value;
            }

            Console.WriteLine($"Invalid number; defaulting to {fallback} day(s).");
            return fallback;
        }

        private static bool ReadYesNo(string prompt)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
            return input == "y" || input == "yes";
        }
    }
}
