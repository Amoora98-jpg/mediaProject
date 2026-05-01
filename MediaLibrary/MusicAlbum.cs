namespace MediaLibrarySystem
{
    /// <summary>
    /// Represents a music album in the media library system.
    /// Inherits from MediaItem and provides music album-specific properties and methods.
    /// </summary>
    public class MusicAlbum : MediaItem
    {
        private string? _artist;
        private int _trackCount;

        /// <summary>
        /// Gets or sets the artist of the music album.
        /// </summary>
        /// <value>The artist's name.</value>
        /// <exception cref="ArgumentException">Thrown when attempting to set an empty or whitespace artist.</exception>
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

        /// <summary>
        /// Gets or sets the number of tracks in the music album.
        /// </summary>
        /// <value>The track count as an integer.</value>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when track count is less than or equal to zero.</exception>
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

        /// <summary>
        /// Initializes a new instance of the MusicAlbum class.
        /// </summary>
        /// <param name="title">The title of the music album.</param>
        /// <param name="year">The release year of the album.</param>
        /// <param name="artist">The artist of the album.</param>
        /// <param name="trackCount">The number of tracks in the album.</param>
        public MusicAlbum(string title, int year, string artist, int trackCount)
            : base(title, year)
        {
            Artist = artist;
            TrackCount = trackCount;
        }

        /// <summary>
        /// Gets detailed display information for the music album.
        /// </summary>
        /// <returns>A formatted string containing album details including artist and track count.</returns>
        public override string GetDisplayInfo()
        {
            return $"{GetBasicInfo()} - Artist: {Artist}, Tracks: {TrackCount}";
        }

        /// <summary>
        /// Gets a short description of the music album.
        /// </summary>
        /// <returns>A concise string with title, artist, and year.</returns>
        public override string GetShortDescription()
        {
            return $"{Title} by {Artist} ({Year})";
        }

        /// <summary>
        /// Gets basic information about the music album.
        /// </summary>
        /// <returns>A string containing title, artist, year, track count, and category.</returns>
        public override string GetBasicInfo()
        {
            return $"{Title} by {Artist} ({Year} tracks: {TrackCount} Category: {GetCategoryInfo()} )";
        }

        /// <summary>
        /// Calculates the estimated value of the music album based on age and market factors.
        /// </summary>
        /// <returns>The estimated monetary value of the album.</returns>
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

        /// <summary>
        /// Gets category information for the music album including era-based classification.
        /// </summary>
        /// <returns>A string describing the album category with era-based classification.</returns>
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