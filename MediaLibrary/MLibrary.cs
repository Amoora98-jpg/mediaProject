namespace MediaLibrarySystem
{
    /// <summary>
    /// Represents a media library that manages a collection of media items.
    /// Provides methods to add, remove, search, and display media items.
    /// </summary>
    public class Mylibrary
    {
        private List<MediaItem> _mediaItems;

        /// <summary>
        /// Initializes a new instance of the Mylibrary class.
        /// </summary>
        public Mylibrary()
        {
            _mediaItems = new List<MediaItem>();
        }

        /// <summary>
        /// Adds a media item to the library.
        /// </summary>
        /// <param name="item">The media item to add.</param>
        /// <exception cref="ArgumentNullException">Thrown when the item parameter is null.</exception>
        public void AddMediaItem(MediaItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "Media item cannot be null.");
            }
            _mediaItems.Add(item);
        }

        /// <summary>
        /// Removes a media item from the library by its media ID.
        /// </summary>
        /// <param name="mediaId">The unique identifier of the media item to remove.</param>
        /// <exception cref="ArgumentException">Thrown when no media item with the specified ID is found.</exception>
        public void RemoveMediaItem(Guid mediaId)
        {
            var itemToRemove = _mediaItems.FirstOrDefault(item => item.MediaId == mediaId);
            if (itemToRemove != null)
            {
                _mediaItems.Remove(itemToRemove);
            }
            else
            {
                throw new ArgumentException("Media item with the specified ID not found.");
            }
        }

        /// <summary>
        /// Displays detailed information for all media items in the library.
        /// </summary>
        public void DisplayAllItems()
        {
            // Use polymorphic method calls to display all items
            foreach (var item in _mediaItems)
            {
                Console.WriteLine(item.GetDisplayInfo());
            }
        }

        /// <summary>
        /// Finds a media item by its title.
        /// </summary>
        /// <param name="title">The title to search for.</param>
        /// <returns>The first media item with the matching title, or null if not found.</returns>
        public MediaItem FindingByTitle(string title)
        {
            return _mediaItems.FirstOrDefault(item => item.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Displays basic information for all media items in the library.
        /// </summary>
        public void DisplaybasicInfo()
        {
            foreach (var item in _mediaItems)
            {
                Console.WriteLine(item.GetBasicInfo());
            }
        }
    }
}