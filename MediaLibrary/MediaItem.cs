namespace MediaLibrarySystem
{
    /// <summary>
    /// Abstract base class representing a media item in the library system.
    /// Provides common properties and methods for all media types.
    /// </summary>
    public abstract class MediaItem : IDisplayable, ISearchable
    {
        private string _title = string.Empty;
        private int _year;
        private Guid _mediaId;

        /// <summary>
        /// Initializes a new instance of the MediaItem class.
        /// </summary>
        /// <param name="title">The title of the media item. Cannot be empty.</param>
        /// <param name="year">The release year of the media item. Must be between 1800 and 2024.</param>
        /// <exception cref="ArgumentException">Thrown when title is null, empty, or whitespace.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when year is outside the valid range.</exception>
        public MediaItem(string title, int year)
        {
            _mediaId = Guid.NewGuid();
            Title = title;
            Year = year;
        }

        /// <summary>
        /// Gets or sets the title of the media item.
        /// </summary>
        /// <value>The title string.</value>
        /// <exception cref="ArgumentException">Thrown when attempting to set an empty or whitespace title.</exception>
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Title cannot be empty.");
                }
                _title = value;
            }
        }

        /// <summary>
        /// Gets or sets the release year of the media item.
        /// </summary>
        /// <value>The release year as an integer.</value>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when year is not between 1800 and 2024.</exception>
        public int Year
        {
            get => _year;
            set
            {
                if (value < 1800 || value > 2024)
                {
                    throw new ArgumentOutOfRangeException(nameof(Year), "Year must be between 1800 and 2024.");
                }
                _year = value;
            }
        }

        /// <summary>
        /// Gets the unique identifier for this media item.
        /// </summary>
        /// <value>The unique GUID identifier.</value>
        public Guid MediaId => _mediaId;

        /// <summary>
        /// Gets the age of the media item in years.
        /// </summary>
        /// <value>The number of years since the release year.</value>
        public int Age => DateTime.Now.Year - Year;

        /// <summary>
        /// Gets a detailed display string for the media item.
        /// </summary>
        /// <returns>A formatted string containing detailed information about the media item.</returns>
        public abstract string GetDisplayInfo();
        
        /// <summary>
        /// Gets a short description of the media item.
        /// </summary>
        /// <returns>A concise string describing the media item.</returns>
        public abstract string GetShortDescription();

        /// <summary>
        /// Gets basic information about the media item.
        /// </summary>
        /// <returns>A string containing the title and year.</returns>
        public virtual string GetBasicInfo()
        {
            return $"{Title} ({Year})";
        }

        /// <summary>
        /// Calculates the estimated monetary value of the media item.
        /// </summary>
        /// <returns>The estimated value as a double.</returns>
        public virtual double GetEstimatedValue()
        {
            // Default implementation: gradual depreciation with floor value
            // Assumes 3-5% annual depreciation
            return Math.Max(2.0, 20.0 * Math.Pow(0.95, Age));
        }

        /// <summary>
        /// Gets category information for the media item.
        /// </summary>
        /// <returns>A string describing the category of the media item.</returns>
        public virtual string GetCategoryInfo()
        {
            return "General Media Item";
        }

        /// <summary>
        /// Determines whether the media item matches the specified search term.
        /// </summary>
        /// <param name="searchTerm">The search term to match against.</param>
        /// <returns>True if the item matches the search term, false otherwise.</returns>
        public virtual bool MatchesSearch(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return false;
            
            string term = searchTerm.ToLower();
            return Title.ToLower().Contains(term) || GetSearchableTerms().Any(t => t.ToLower().Contains(term));
        }

        /// <summary>
        /// Gets a list of terms that can be searched for this media item.
        /// </summary>
        /// <returns>A list of strings containing searchable terms.</returns>
        public virtual List<string> GetSearchableTerms()
        {
            return new List<string> { Title, Year.ToString(), GetCategoryInfo() };
        }
    }
}