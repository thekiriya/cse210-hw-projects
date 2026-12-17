using System;
using System.Collections.Generic;
using System.Linq;

namespace PlantWateringTracker
{
    // ENCAPSULATION: The List<Plant> is private so external code cannot corrupt
    // the collection directly; all changes go through validated methods.
    public class Garden
    {
        private readonly List<Plant> _plants = new List<Plant>();

        public string GardenName { get; }

        public int Count => _plants.Count;

        public Garden(string gardenName)
        {
            GardenName = string.IsNullOrWhiteSpace(gardenName) ? "My Garden" : gardenName.Trim();
        }

        public void AddPlant(Plant plant)
        {
            if (plant == null)
            {
                Console.WriteLine("Cannot add a null plant.");
                return;
            }

            _plants.Add(plant);
            Console.WriteLine($"Added '{plant.Name}' to {GardenName}.");
        }

        public bool RemovePlantByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return false;
            }

            Plant? match = _plants.FirstOrDefault(
                p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                return false;
            }

            _plants.Remove(match);
            Console.WriteLine($"Removed '{match.Name}' from {GardenName}.");
            return true;
        }

        public Plant? FindPlantByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            return _plants.FirstOrDefault(
                p => p.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public List<Plant> GetPlantsNeedingWater()
        {
            return _plants
                .Where(p => p.IsWateringDue)
                .OrderBy(p => p.NextWateringDate)
                .ToList();
        }

        // POLYMORPHISM: Loops through Plant references and invokes each plant's
        // overridden DisplayCareInfo() implementation.
        public void DisplayAllPlants()
        {
            Console.WriteLine($"\n=== {GardenName} ({_plants.Count} plant(s)) ===");

            if (_plants.Count == 0)
            {
                Console.WriteLine("No plants in your garden yet.");
                return;
            }

            foreach (Plant plant in _plants)
            {
                plant.DisplayCareInfo();
                Console.WriteLine();
            }
        }
    }
}
