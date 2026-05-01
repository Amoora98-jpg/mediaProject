namespace MediaLibrarySystem
{
    /// <summary>
    /// Defines methods for objects that can be searched and filtered.
    /// Provides functionality to match search terms and retrieve searchable content.
    /// </summary>
    public interface ISearchable
    {
        /// <summary>
        /// Determines whether the object matches the specified search term.
        /// </summary>
        /// <param name="searchTerm">The search term to match against.</param>
        /// <returns>True if the object matches the search term, false otherwise.</returns>
        bool MatchesSearch(string searchTerm);

        /// <summary>
        /// Gets a list of terms that can be searched for this object.
        /// </summary>
        /// <returns>A list of strings containing searchable terms.</returns>
        List<string> GetSearchableTerms();
    }
}