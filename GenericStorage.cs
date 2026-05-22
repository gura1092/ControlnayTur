using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ControlnayTur.Program;

namespace ControlnayTur
{
    internal class GenericStorage<T>
    {
        private readonly List<T> _items = new List<T>();

        public event QuestEventHandler<T> OnItemAdded;
        public event QuestEventHandler<T> OnItemSelected;

        public void Add(T item)
        {
            _items.Add(item);
            OnItemAdded?.Invoke(item);
        }

        public async Task LoadFromFileAsync(string filePath, Func<string, T> parser)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл {filePath} не найден");

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    try
                    {
                        T item = parser(line);
                        Add(item);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при парсинге строки '{line}': {ex.Message}");
                    }
                }
            }
        }

        public void LoadFromFile(string filePath, Func<string, T> parser)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл {filePath} не найден");

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                T item = parser(line);
                Add(item);
            }
        }

        public IEnumerable<T> GetFilteredItems(IFilterQuest<T> filter)
        {
            foreach (var item in _items)
            {
                if (filter.IsMatch(item))
                {
                    OnItemSelected?.Invoke(item);
                    yield return item;
                }
            }
        }

        public int Count => _items.Count;

        public void PrintAll()
        {
            foreach (var item in _items)
            {
                Console.WriteLine(item?.ToString());
            }
        }
    }
}
