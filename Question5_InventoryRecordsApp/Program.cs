using System;

class Program
{
    static void Main()
    {
        // Use a simple file name in the project folder
        string filePath = "inventory.json";

        var app = new InventoryApp(filePath);

        Console.WriteLine("== Seeding sample data ==");
        app.SeedSampleData();

        Console.WriteLine("\n== Saving data to file ==");
        app.SaveData();

        Console.WriteLine("\n== Clearing in-memory data to simulate new session ==");
        app = new InventoryApp(filePath); // fresh app instance simulates new session

        Console.WriteLine("\n== Loading data from file ==");
        app.LoadData();

        Console.WriteLine("\n== Printing all loaded items ==");
        app.PrintAllItems();

        Console.WriteLine("\nDone. Check inventory.json in the project folder.");
    }
}
