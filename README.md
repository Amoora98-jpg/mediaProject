# Media Library System

A simple .NET media library project that models a collection of media items such as books, DVDs, and music albums.

## Overview

This repository contains a media management system written in C#. The project demonstrates:

- an abstract base class `MediaItem`
- derived classes for different media categories (`Book`, `DVD`, `MusicAlbum`)
- interface-based abstraction for display and search behavior
- media metadata validation and value estimation
- a small console application for library interaction

## Project Structure

- `MediaLibrary/MediaItem.cs` - abstract base class for media items
- `MediaLibrary/Book.cs` - book-specific implementation
- `MediaLibrary/DVD.cs` - DVD-specific implementation
- `MediaLibrary/MusicAlbum.cs` - music album implementation
- `MediaLibrary/IDisplayable.cs` - display contract interface
- `MediaLibrary/ISearchable.cs` - searchable contract interface
- `MediaLibrary/MLibrary.cs` - library manager for adding, removing, and displaying items
- `MediaLibrary/Program.cs` - console entry point

## Features

- `MediaItem` provides common validated properties (`Title`, `Year`, `MediaId`)
- `GetDisplayInfo()` and `GetBasicInfo()` methods support polymorphic output
- `GetShortDescription()` provides concise item summaries
- `MatchesSearch()` and `GetSearchableTerms()` support media search
- Value estimation uses category-specific depreciation rules

## Getting Started

### Prerequisites

- .NET SDK 10.0 or later

### Build

From the repository root:

```bash
cd MediaLibrary
dotnet build
```

### Run

```bash
dotnet run
```

## Notes

The sample console application currently seeds the library with a couple of example items and demonstrates basic display output.

## License

This repository does not include a license file. Add one if you want to publish the project publicly.
