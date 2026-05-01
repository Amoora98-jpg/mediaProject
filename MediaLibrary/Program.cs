using MediaLibrarySystem;
Console.WriteLine("Welcome to the Media Library Management System!");
Console.WriteLine("=============================================");
// TODO: Add your media library logic here
Mylibrary library = new Mylibrary();
// Adding some media items to the library
library.AddMediaItem(new Book("The Great Gatsby", 1925, "F. Scott Fitzgerald", 218));
library.AddMediaItem(new DVD("Inception", 2010, "Christopher Nolan", 148));
// Display all items in the library
library.DisplaybasicInfo();

Console.WriteLine("Thank you for using the Media Library System!");
Console.ReadLine(); // Keep console open