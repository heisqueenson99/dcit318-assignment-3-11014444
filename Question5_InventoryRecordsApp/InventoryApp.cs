using System;

public class InventoryApp
{
    private InventoryLogger<InventoryItem> _logger;

    public InventoryApp(string filePath)
    {
        _logger = new InventoryLogger<InventoryItem>(filePath);
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "USB Cable", 50, DateTime.Now));
        _logger.Add(new InventoryItem(2, "Keyboard", 20, DateTime.Now));
        _logger.Add(new InventoryItem(3, "Mouse", 30, DateTime.Now));
        _logger.Add(new InventoryItem(4, "Monitor", 10, DateTime.Now));
    }

    public void SaveData()
    {
        _logger.SaveToFile();
    }

    public void LoadData()
    {
        _logger.LoadFromFile();
    }

    public void PrintAllItems()
    {
        var items = _logger.GetAll();
        if (items.Count == 0)
        {
            Console.WriteLine("No items to display.");
            return;
        }

        Console.WriteLine("Inventory items:");
        foreach (var item in items)
        {
            Console.WriteLine($"{item.Id}: {item.Name} - Qty: {item.Quantity}, DateAdded: {item.DateAdded}");
        }
    }

    public void ClearMemory()
    {
        // Recreate the logger in memory (simulates new session)
        _logger = new InventoryLogger<InventoryItem>(_logger.FilePath);
    }
}
