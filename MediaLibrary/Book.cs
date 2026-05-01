namespace MediaLibrarySystem
{
    public class Book : MediaItem
    {
        private string? _author;
        private int _pageCount;
        //prperties
        public string? Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Author cannot be empty.");
                }
                _author = value;
            }
        }
        public int PageCount
        {
            get => _pageCount;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(PageCount), "Page count must be greater than zero.");
                }
                _pageCount = value;
            }
        }
        // Additional properties specific to books can be added here
        public Book(string title, int year, string author, int pageCount)
            : base(title, year)
        {
            Author = author;
            PageCount = pageCount;
        }
        public override string GetDisplayInfo()
        {
            return $"{GetBasicInfo()} - Author: {Author}, Pages: {PageCount}";
        }

        public override string GetShortDescription()
        {
            return $"{Title} by {Author} ({Year})";
        }
        public override string GetBasicInfo()
        {
            return $"{Title} by {Author} ({Year} pages: {PageCount} pages Category: {GetCategoryInfo()} )";
        }
        public override double GetEstimatedValue()
        {
            // Books: age-dependent valuation
            // Recent books: depreciate moderately (3% annually)
            // Older books (20+ years): can appreciate (classics, rare editions)
            double baseValue = 8.0;
            if (Age < 5)
                return baseValue * Math.Pow(0.97, Age); // Moderate depreciation for recent books
            else if (Age < 20)
                return baseValue * Math.Pow(0.99, Age); // Minimal depreciation for established books
            else
                return Math.Max(3.0, 6.0 * Math.Pow(1.02, Age - 20)); // Classics appreciate!
        }

        public override string GetCategoryInfo()
        {
            // Enhanced category with author and age classification
            if (Age <= 2)
                return $"Book - {Author} (New)";
            else if (Age <= 20)
                return $"Book - {Author} (Standard)";
            else
                return $"Book - {Author} (Rare/Collectible)";
        }
    }
}