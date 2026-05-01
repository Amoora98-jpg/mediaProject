namespace MediaLibrarySystem
{
    public abstract class MediaItem : IDisplayable, ISearchable
    {
        private string _title = string.Empty;
        private int _year;
        private Guid _mediaId;

        public MediaItem(string title, int year)
        {
            _mediaId = Guid.NewGuid();
            Title = title;
            Year = year;
        }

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

        public Guid MediaId => _mediaId;
        public int Age => DateTime.Now.Year - Year;

        public abstract string GetDisplayInfo();
        
        public abstract string GetShortDescription();

        public virtual string GetBasicInfo()
        {
            return $"{Title} ({Year})";
        }

        public virtual double GetEstimatedValue()
        {
            // Default implementation: gradual depreciation with floor value
            // Assumes 3-5% annual depreciation
            return Math.Max(2.0, 20.0 * Math.Pow(0.95, Age));
        }

        public virtual string GetCategoryInfo()
        {
            return "General Media Item";
        }

        public virtual bool MatchesSearch(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return false;
            
            string term = searchTerm.ToLower();
            return Title.ToLower().Contains(term) || GetSearchableTerms().Any(t => t.ToLower().Contains(term));
        }

        public virtual List<string> GetSearchableTerms()
        {
            return new List<string> { Title, Year.ToString(), GetCategoryInfo() };
        }
    }
}