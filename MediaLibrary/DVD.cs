namespace MediaLibrarySystem
{
    public class DVD : MediaItem
    {
        private string? _director;
        private int _runtimeMinutes;
        // Properties
        public string? Director
        {
            get => _director;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Director cannot be empty.");
                }
                _director = value;
            }
        }
        public int RuntimeMinutes
        {
            get => _runtimeMinutes;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(RuntimeMinutes), "Runtime must be greater than zero.");
                }
                _runtimeMinutes = value;
            }
        }
        // Additional properties specific to DVDs can be added here
        public DVD(string title, int year, string director, int runtimeMinutes)
            : base(title, year)
        {
            Director = director;
            RuntimeMinutes = runtimeMinutes;
        }
        public override string GetDisplayInfo()
        {
            return $"{GetBasicInfo()} - Director: {Director}, Runtime: {RuntimeMinutes} minutes";
        }

        public override string GetShortDescription()
        {
            return $"{Title} directed by {Director} ({Year})";
        }
        public override string GetBasicInfo()
        {
            return $"{Title} directed by {Director} ({Year} minutes: {RuntimeMinutes} Category: {GetCategoryInfo()} )";
        }
        public override double GetEstimatedValue()
        {
            // DVDs depreciate quickly (7-8% annually) due to physical media obsolescence
            // Newer DVDs: steep depreciation. Older collectible DVDs: may stabilize in value
            double baseValue = 15.0;
            if (Age < 2)
                return baseValue * Math.Pow(0.85, Age); // Fast depreciation for new DVDs
            else if (Age < 10)
                return baseValue * Math.Pow(0.92, Age); // Moderate depreciation
            else
                return Math.Max(1.0, 3.0 * Math.Pow(0.97, Age - 10)); // Vintage DVDs stabilize
        }

        public override string GetCategoryInfo()
        {
            // Enhanced category info with age-based classification
            if (Age <= 2)
                return "DVD Movie (Recent)";
            else if (Age <= 10)
                return "DVD Movie (Standard)";
            else
                return "DVD Movie (Vintage/Collectible)";
        }
    }
}