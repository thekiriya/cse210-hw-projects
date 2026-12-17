using System;

namespace PlantWateringTracker
{
    // INHERITANCE: Inherits shared properties and watering logic from Plant.
    public class OutdoorPlant : Plant
    {
        public string SunExposure { get; set; }
        public bool SensitiveToFrost { get; set; }

        public OutdoorPlant(
            string name,
            string species,
            int wateringIntervalDays,
            string sunExposure,
            bool sensitiveToFrost,
            DateTime? lastWateredDate = null)
            : base(name, species, wateringIntervalDays, lastWateredDate)
        {
            SunExposure = string.IsNullOrWhiteSpace(sunExposure) ? "Partial Sun" : sunExposure.Trim();
            SensitiveToFrost = sensitiveToFrost;
        }

        // POLYMORPHISM: Overrides DisplayCareInfo() with outdoor-specific guidance.
        public override void DisplayCareInfo()
        {
            string frostTip = SensitiveToFrost
                ? "Cover or bring indoors if frost is forecast."
                : "Generally hardy in cool weather.";

            Console.WriteLine($"[OUTDOOR] {Name} ({Species}) - {SunExposure}");
            Console.WriteLine($"  Schedule : Every {WateringIntervalDays} day(s) | {GetWateringStatusSummary()}");
            Console.WriteLine($"  Care Tip : Water deeply at the base in morning/evening. {frostTip}");
        }
    }
}
