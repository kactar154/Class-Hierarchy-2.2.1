
using Class_Hierarchy;

Mansion home = new("My Building", "123 Main St",25,15000);
Apartment apt = new("My Apartment", "456 Elm St", 3, 500);
Console.WriteLine($"Home Name: {home.name}, Location: {home.location}, Number of Rooms: {home.numberOfRooms} Sqaurefeet:{home.sqaureFeet}");
Console.WriteLine($"Home Name: {apt.name}, Location: {apt.location}, Number of Rooms: {apt.numberOfRooms} Sqaurefeet:{apt.sqaureFeet}");

