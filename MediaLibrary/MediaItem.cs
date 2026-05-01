namespace MediaLibrarySystem
{
    public abstract class MediaItem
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

        public abstract string GetDisplayInfo();

        public virtual string GetBasicInfo()
        {
            return $"{Title} ({Year})";
        }
    }
}