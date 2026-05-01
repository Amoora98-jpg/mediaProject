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
    }
}