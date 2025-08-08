class Program
{
    static void Main()
    {
        var manager = new WarehouseManager();

        manager.SeedData();

        Console.WriteLine("Grocery Items:");
        manager.PrintAllItems(manager.Groceries);

        Console.WriteLine("\nElectronic Items:");
        manager.PrintAllItems(manager.Electronics);

        // Test duplicate
        try
        {
            manager.Electronics.AddItem(new ElectronicItem(1, "Tablet", 5, "Apple", 12));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        // Test remove non-existent
        manager.RemoveItemById(manager.Groceries, 99);

        // Test invalid quantity
        try
        {
            manager.Electronics.UpdateQuantity(2, -5);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
