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
        public override string GetBasicInfo()
        {
            return $"{Title} by {Author} ({Year})";
        }
        public override double GetEstimatedValue()
        {
            // Books might depreciate based on age and page count
            int age = DateTime.Now.Year - Year;
            double baseValue = 10.0; // Base value for books
            double depreciation = age * 0.5 + (PageCount / 100.0); // Depreciation based on age and page count
            return Math.Max(1.0, baseValue - depreciation); // Ensure a minimum value of 1.0
        }
        public override string GetCategoryInfo()
        {   // Override to provide specific category information for books
            return "Book"; 
        }
    }
}