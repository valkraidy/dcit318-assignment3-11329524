using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class WareHouseManager
    {
        private readonly InventoryRepository<ElectronicItem> _electronics = new();
        private readonly InventoryRepository<GroceryItem> _groceries = new();

        public void SeedData()
        {
            Console.WriteLine("\n==== QUESTION 3: Seeding Warehouse ====");
            _electronics.AddItem(new ElectronicItem(1, "Smartphone", 15, "XBrand", 24));
            _electronics.AddItem(new ElectronicItem(2, "Laptop", 7, "YTech", 12));
            _electronics.AddItem(new ElectronicItem(3, "Headphones", 30, "ZAudio", 6));

            _groceries.AddItem(new GroceryItem(1, "Rice 5kg", 50, DateTime.Today.AddMonths(12)));
            _groceries.AddItem(new GroceryItem(2, "Milk 1L", 80, DateTime.Today.AddMonths(3)));
            _groceries.AddItem(new GroceryItem(3, "Eggs (Tray)", 40, DateTime.Today.AddDays(21)));
        }

        public void PrintAllItems<T>(InventoryRepository<T> repo) where T : IInventoryItem
        {
            foreach (var item in repo.GetAllItems())
                Console.WriteLine("  - " + item);
        }

        public void IncreaseStock<T>(InventoryRepository<T> repo, int id, int quantity) where T : IInventoryItem
        {
            try
            {
                var item = repo.GetItemById(id);
                repo.UpdateQuantity(id, item.Quantity + quantity);
                Console.WriteLine($"Stock increased for Id={id}. New Qty={(item.Quantity)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error IncreaseStock] {ex.Message}");
            }
        }

        public void RemoveItemById<T>(InventoryRepository<T> repo, int id) where T : IInventoryItem
        {
            try
            {
                repo.RemoveItem(id);
                Console.WriteLine($"Removed item Id={id}.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error RemoveItem] {ex.Message}");
            }
        }

        public void Run()
        {
            SeedData();
            Console.WriteLine("All Grocery Items:");
            PrintAllItems(_groceries);
            Console.WriteLine("All Electronic Items:");
            PrintAllItems(_electronics);

            Console.WriteLine("\n-- Triggering Errors --");
            try { _electronics.AddItem(new ElectronicItem(1, "DuplicatePhone", 5, "XBrand", 24)); }
            catch (Exception ex) { Console.WriteLine("Duplicate add: " + ex.Message); }

            RemoveItemById(_groceries, 999); // non-existent

            try { _groceries.UpdateQuantity(1, -5); }
            catch (Exception ex) { Console.WriteLine("Invalid update: " + ex.Message); }
        }
    }
}
