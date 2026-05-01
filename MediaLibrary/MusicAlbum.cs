namespace MediaLibrarySystem
{
    public class MusicAlbum : MediaItem
    {
        private string? _artist;
        private int _trackCount;
        // Properties
        public string? Artist
        {
            get => _artist;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Artist cannot be empty.");
                }
                _artist = value;
            }
        }
        public int TrackCount
        {
            get => _trackCount;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(TrackCount), "Track count must be greater than zero.");
                }
                _trackCount = value;
            }
        }
        // Additional properties specific to music albums can be added here
        public MusicAlbum(string title, int year, string artist, int trackCount)
            : base(title, year)
        {
            Artist = artist;
            TrackCount = trackCount;
        }
        public override string GetDisplayInfo()
        {
            return $"{GetBasicInfo()} - Artist: {Artist}, Tracks: {TrackCount}";
        }
        public override string GetBasicInfo()
        {
            return $"{Title} by {Artist} ({Year})";
        }
        public override double GetEstimatedValue()
        {
            // Music albums might have a different depreciation pattern
            int age = DateTime.Now.Year - Year;
            return Math.Max(3.0, 15.0 - (age * 1.5)); // Moderate depreciation for music albums
        }
        public override string GetCategoryInfo()
        {   // Override to provide specific category information for music albums
            return "Music Album";
        }
    }
}