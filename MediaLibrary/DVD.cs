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
        public override string GetBasicInfo()
        {
            return $"{Title} directed by {Director} ({Year})";
        }
        public override double GetEstimatedValue()
        {
            // DVDs might depreciate faster than other media items
            int age = DateTime.Now.Year - Year;
            return Math.Max(2.0, 20.0 - (age * 3.0)); // Faster depreciation for DVDs
        }
        public override string GetCategoryInfo()
        {   // Override to provide specific category information for DVDs
            return "DVD Movie";
        }
    }
}