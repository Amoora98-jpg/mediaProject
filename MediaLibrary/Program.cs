using MediaLibrarySystem;
Console.WriteLine("Welcome to the Media Library Management System!");
Console.WriteLine("=============================================");
// TODO: Add your media library logic here
MediaItem mediaItem = new Book("The Great Gatsby", 1925, "F. Scott Fitzgerald", 218);
Console.WriteLine(mediaItem.GetDisplayInfo());

Console.WriteLine("Thank you for using the Media Library System!");
Console.ReadLine(); // Keep console open