using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class InventoryLogger<T> where T : IInventoryEntity
    {
        private readonly List<T> _log = new();
        private readonly string _filePath;

        public InventoryLogger(string filePath)
        {
            _filePath = filePath;
        }

        public void Add(T item) => _log.Add(item);
        public List<T> GetAll() => new(_log);

        public void SaveToFile()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(_log, options);
                using var sw = new StreamWriter(_filePath);
                sw.Write(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[SaveToFile Error] " + ex.Message);
            }
        }

        public void LoadFromFile()
        {
            try
            {
                if (!File.Exists(_filePath)) { Console.WriteLine("No log file found to load."); return; }
                using var sr = new StreamReader(_filePath);
                var json = sr.ReadToEnd();
                var items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                _log.Clear();
                _log.AddRange(items);
            }
            catch (Exception ex)
            {
                Console.WriteLine("[LoadFromFile Error] " + ex.Message);
            }
        }
    }
}
