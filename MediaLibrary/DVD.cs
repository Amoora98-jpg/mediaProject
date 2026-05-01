namespace MediaLibrarySystem
{
    /// <summary>
    /// Represents a DVD movie in the media library system.
    /// Inherits from MediaItem and provides DVD-specific properties and methods.
    /// </summary>
    public class DVD : MediaItem
    {
        private string? _director;
        private int _runtimeMinutes;

        /// <summary>
        /// Gets or sets the director of the DVD movie.
        /// </summary>
        /// <value>The director's name.</value>
        /// <exception cref="ArgumentException">Thrown when attempting to set an empty or whitespace director.</exception>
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

        /// <summary>
        /// Gets or sets the runtime of the DVD in minutes.
        /// </summary>
        /// <value>The runtime in minutes as an integer.</value>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when runtime is less than or equal to zero.</exception>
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

        /// <summary>
        /// Initializes a new instance of the DVD class.
        /// </summary>
        /// <param name="title">The title of the DVD movie.</param>
        /// <param name="year">The release year of the DVD.</param>
        /// <param name="director">The director of the movie.</param>
        /// <param name="runtimeMinutes">The runtime of the movie in minutes.</param>
        public DVD(string title, int year, string director, int runtimeMinutes)
            : base(title, year)
        {
            Director = director;
            RuntimeMinutes = runtimeMinutes;
        }

        /// <summary>
        /// Gets detailed display information for the DVD.
        /// </summary>
        /// <returns>A formatted string containing DVD details including director and runtime.</returns>
        public override string GetDisplayInfo()
        {
            return $"{GetBasicInfo()} - Director: {Director}, Runtime: {RuntimeMinutes} minutes";
        }

        /// <summary>
        /// Gets a short description of the DVD.
        /// </summary>
        /// <returns>A concise string with title, director, and year.</returns>
        public override string GetShortDescription()
        {
            return $"{Title} directed by {Director} ({Year})";
        }

        /// <summary>
        /// Gets basic information about the DVD.
        /// </summary>
        /// <returns>A string containing title, director, year, runtime, and category.</returns>
        public override string GetBasicInfo()
        {
            return $"{Title} directed by {Director} ({Year} minutes: {RuntimeMinutes} Category: {GetCategoryInfo()} )";
        }

        /// <summary>
        /// Calculates the estimated value of the DVD based on age and market factors.
        /// </summary>
        /// <returns>The estimated monetary value of the DVD.</returns>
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

        /// <summary>
        /// Gets category information for the DVD including age-based classification.
        /// </summary>
        /// <returns>A string describing the DVD category with age-based classification.</returns>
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