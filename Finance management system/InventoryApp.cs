using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class InventoryApp
    {
        private readonly InventoryLogger<InventoryItem> _logger = new("inventory_log.json");

        public void SeedSampleData()
        {
            Console.WriteLine("\n==== QUESTION 5: Seeding Inventory Records ====");
            _logger.Add(new InventoryItem(1, "USB Cable", 100, DateTime.Now));
            _logger.Add(new InventoryItem(2, "HDMI Cable", 60, DateTime.Now));
            _logger.Add(new InventoryItem(3, "SSD 1TB", 25, DateTime.Now));
            _logger.Add(new InventoryItem(4, "Keyboard", 40, DateTime.Now));
            _logger.Add(new InventoryItem(5, "Mouse", 55, DateTime.Now));
        }

        public void SaveData() => _logger.SaveToFile();
        public void LoadData() => _logger.LoadFromFile();

        public void PrintAllItems()
        {
            foreach (var item in _logger.GetAll())
                Console.WriteLine($"  - {item}");
        }

        public void Run()
        {
            SeedSampleData();
            SaveData();

            // Simulate a new session by creating a fresh logger and loading
            var fresh = new InventoryLogger<InventoryItem>("inventory_log.json");
            fresh.LoadFromFile();

            Console.WriteLine("Loaded items from file:");
            foreach (var item in fresh.GetAll())
                Console.WriteLine("  - " + item);
        }
    }
}
