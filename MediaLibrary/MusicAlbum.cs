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

        public override string GetShortDescription()
        {
            return $"{Title} by {Artist} ({Year})";
        }
        public override string GetBasicInfo()
        {
            return $"{Title} by {Artist} ({Year} tracks: {TrackCount} Category: {GetCategoryInfo()} )";
        }
        public override double GetEstimatedValue()
        {
            // Music albums: slower depreciation (2-4% annually)
            // Original/vintage pressings can appreciate. Digital era albums depreciate slower
            double baseValue = 12.0;
            if (Age < 5)
                return baseValue * Math.Pow(0.96, Age); // Minimal depreciation for recent albums
            else if (Age < 30)
                return baseValue * Math.Pow(0.98, Age); // Very gradual depreciation
            else
                return Math.Max(2.0, 8.0 * Math.Pow(1.01, Age - 30)); // Vintage pressings appreciate!
        }

        public override string GetCategoryInfo()
        {
            // Enhanced category info with era-based classification
            if (Age <= 5)
                return $"Music Album - {Artist} (Modern)";
            else if (Age <= 20)
                return $"Music Album - {Artist} (Contemporary)";
            else
                return $"Music Album - {Artist} (Vintage/Collectible)";
        }
    }
}