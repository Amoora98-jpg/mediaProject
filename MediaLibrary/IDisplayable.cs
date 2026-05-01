namespace MediaLibrarySystem
{
    /// <summary>
    /// Defines methods for objects that can be displayed in different formats.
    /// Provides both detailed and short representations of the object.
    /// </summary>
    public interface IDisplayable
    {
        /// <summary>
        /// Gets a detailed display string for the object.
        /// </summary>
        /// <returns>A formatted string containing detailed information about the object.</returns>
        string GetDisplayInfo();

        /// <summary>
        /// Gets a short description of the object.
        /// </summary>
        /// <returns>A concise string describing the object.</returns>
        string GetShortDescription();
    }
}