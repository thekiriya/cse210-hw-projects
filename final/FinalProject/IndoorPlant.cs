using System;

namespace PlantWateringTracker
{
    // INHERITANCE: Inherits shared properties and watering logic from Plant.
    public class IndoorPlant : Plant
    {
        public string RoomLocation { get; set; }
        public bool NeedsMistOrHumidity { get; set; }

        public IndoorPlant(
            string name,
            string species,
            int wateringIntervalDays,
            string roomLocation,
            bool needsMistOrHumidity,
            DateTime? lastWateredDate = null)
            : base(name, species, wateringIntervalDays, lastWateredDate)
        {
            RoomLocation = string.IsNullOrWhiteSpace(roomLocation) ? "Living Room" : roomLocation.Trim();
            NeedsMistOrHumidity = needsMistOrHumidity;
        }

        // POLYMORPHISM: Overrides DisplayCareInfo() with indoor-specific guidance.
        public override void DisplayCareInfo()
        {
            string humidityTip = NeedsMistOrHumidity
                ? "Mist leaves or keep near a humidifier/pebble tray."
                : "Normal indoor air humidity is fine; avoid cold drafts.";

            Console.WriteLine($"[INDOOR] {Name} ({Species}) - {RoomLocation}");
            Console.WriteLine($"  Schedule : Every {WateringIntervalDays} day(s) | {GetWateringStatusSummary()}");
            Console.WriteLine($"  Care Tip : Check top inch of soil before watering. {humidityTip}");
        }
    }
}
