namespace MediaLibrarySystem
{
    public class Mylibrary
    {
        private List<MediaItem> _mediaItems;
        public Mylibrary()
        {
            _mediaItems = new List<MediaItem>();
        }
        public void AddMediaItem(MediaItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item), "Media item cannot be null.");
            }
            _mediaItems.Add(item);
        }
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
        public void DisplayAllItems()
        {
            // Use polymorphic method calls to display all items
            foreach (var item in _mediaItems)
            {
                Console.WriteLine(item.GetDisplayInfo());
            }
        }
        // TODO: Implement FindByTitle method
        public MediaItem FindingByTitle(string title)
        {
            return _mediaItems.FirstOrDefault(item => item.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }
        public void DisplaybasicInfo()
        {
            foreach (var item in _mediaItems)
            {
                Console.WriteLine(item.GetBasicInfo());
            }
        }
    }
}