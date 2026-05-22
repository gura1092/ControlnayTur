using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlnayTur
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Система квестов");

            var storage = new GenericStorage<InfoQuest>();

            storage.OnItemAdded += (quest) => Console.WriteLine($"Загружен квест: {quest}");
            storage.OnItemSelected += (quest) => Console.WriteLine($"Выбран квест: {quest}");

            Console.WriteLine("Загрузка квестов из файла quests.txt...");
            await storage.LoadFromFileAsync("quests.txt", ParseQuest);
            Console.WriteLine($"Загрузка завершена. Всего квестов: {storage.Count}\n");

            Console.WriteLine("Создана ленивая выборка активных квестов.");
            Console.WriteLine("До перебора квесты ещё не выбраны.\n");

            var activeQuests = storage.GetFilteredItems(new ActiveQuest());

            Console.WriteLine("Начинаем перебор активных квестов:");
            foreach (var quest in activeQuests)
            {
                Console.WriteLine($"Активный квест: {quest}");
            }

            Console.WriteLine();

            Console.WriteLine("Дорогие квесты (награда >= 200):");
            foreach (var quest in storage.GetFilteredItems(new ExpensiveQuest(200)))
            {
                Console.WriteLine($"Дорогой квест: {quest}");
            }

            Console.WriteLine("\nПрограмма завершена.");
        }

        static InfoQuest ParseQuest(string line)
        {
            string[] parts = line.Split(';');
            if (parts.Length != 3)
                throw new FormatException($"Неверный формат строки: {line}");

            string name = parts[0].Trim();

            QuestStatus status;
            string statusStr = parts[1].Trim();
            switch (statusStr)
            {
                case "Active":
                    status = QuestStatus.Active;
                    break;
                case "Completed":
                    status = QuestStatus.Completed;
                    break;
                case "Locked":
                    status = QuestStatus.Locked;
                    break;
                default:
                    throw new ArgumentException($"Неверный статус: {statusStr}");
            }

            if (!int.TryParse(parts[2].Trim(), out int reward))
                throw new FormatException($"Неверная награда: {parts[2]}");


            
            return new InfoQuest(name, status.ToString(), reward);
        }
        public delegate void QuestEventHandler<T>(T item);
    }
}
