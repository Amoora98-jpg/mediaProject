namespace MediaLibrarySystem
{
    /// <summary>
    /// Represents a book in the media library system.
    /// Inherits from MediaItem and provides book-specific properties and methods.
    /// </summary>
    public class Book : MediaItem
    {
        private string? _author;
        private int _pageCount;

        /// <summary>
        /// Gets or sets the author of the book.
        /// </summary>
        /// <value>The author's name.</value>
        /// <exception cref="ArgumentException">Thrown when attempting to set an empty or whitespace author.</exception>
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

        /// <summary>
        /// Gets or sets the number of pages in the book.
        /// </summary>
        /// <value>The page count as an integer.</value>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when page count is less than or equal to zero.</exception>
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

        /// <summary>
        /// Initializes a new instance of the Book class.
        /// </summary>
        /// <param name="title">The title of the book.</param>
        /// <param name="year">The publication year of the book.</param>
        /// <param name="author">The author of the book.</param>
        /// <param name="pageCount">The number of pages in the book.</param>
        public Book(string title, int year, string author, int pageCount)
            : base(title, year)
        {
            Author = author;
            PageCount = pageCount;
        }

        /// <summary>
        /// Gets detailed display information for the book.
        /// </summary>
        /// <returns>A formatted string containing book details including author and page count.</returns>
        public override string GetDisplayInfo()
        {
            return $"{GetBasicInfo()} - Author: {Author}, Pages: {PageCount}";
        }

        /// <summary>
        /// Gets a short description of the book.
        /// </summary>
        /// <returns>A concise string with title, author, and year.</returns>
        public override string GetShortDescription()
        {
            return $"{Title} by {Author} ({Year})";
        }

        /// <summary>
        /// Gets basic information about the book.
        /// </summary>
        /// <returns>A string containing title, author, year, page count, and category.</returns>
        public override string GetBasicInfo()
        {
            return $"{Title} by {Author} ({Year} pages: {PageCount} pages Category: {GetCategoryInfo()} )";
        }

        /// <summary>
        /// Calculates the estimated value of the book based on age and market factors.
        /// </summary>
        /// <returns>The estimated monetary value of the book.</returns>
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

        /// <summary>
        /// Gets category information for the book including age classification.
        /// </summary>
        /// <returns>A string describing the book category with age-based classification.</returns>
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