using System;

namespace PlantWateringTracker
{
    // ABSTRACTION: Defines the shared blueprint for all plants without specifying
    // every detail of how care instructions are formatted.
    // ENCAPSULATION: Keeps core state protected/private and exposes safe properties
    // and methods to update watering status.
    public abstract class Plant
    {
        private string _name = string.Empty;
        private string _species = string.Empty;
        private int _wateringIntervalDays;
        private DateTime _lastWateredDate;

        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value) ? "Unnamed Plant" : value.Trim();
        }

        public string Species
        {
            get => _species;
            set => _species = string.IsNullOrWhiteSpace(value) ? "Unknown Species" : value.Trim();
        }

        public int WateringIntervalDays
        {
            get => _wateringIntervalDays;
            set => _wateringIntervalDays = value < 1 ? 1 : value; // Prevents 0 or negative intervals
        }

        public DateTime LastWateredDate
        {
            get => _lastWateredDate;
            private set => _lastWateredDate = value;
        }

        protected Plant(string name, string species, int wateringIntervalDays, DateTime? lastWateredDate = null)
        {
            Name = name;
            Species = species;
            WateringIntervalDays = wateringIntervalDays;
            LastWateredDate = (lastWateredDate ?? DateTime.Today).Date;
        }

        public DateTime NextWateringDate => LastWateredDate.AddDays(WateringIntervalDays);

        public int DaysUntilWatering => (NextWateringDate - DateTime.Today).Days;

        public bool IsWateringDue => DateTime.Today >= NextWateringDate;

        public void WaterNow()
        {
            LastWateredDate = DateTime.Today;
        }

        // POLYMORPHISM: Each derived class provides its own care instructions.
        public abstract void DisplayCareInfo();

        protected string GetWateringStatusSummary()
        {
            if (DaysUntilWatering < 0)
            {
                return $"OVERDUE by {Math.Abs(DaysUntilWatering)} day(s) (was due {NextWateringDate:MMM dd})";
            }

            if (DaysUntilWatering == 0)
            {
                return "DUE TODAY";
            }

            return $"Due in {DaysUntilWatering} day(s) ({NextWateringDate:MMM dd})";
        }
    }
}
