using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("sem_1_lab_05_save_manager.Tests")]

namespace sem_1_lab_05_save_manager
{
    public class Program
    {
        static void Main(string[] strings)
        {
            string indexName = "index.json";
            string saves = "saves";
            string backups = "backups";
            Directory.CreateDirectory(saves);
            Directory.CreateDirectory(backups);
            List<SaveEntry> entries = LoadIndex(indexName);
            if (entries == null)
            {
                return;
            }
            while (true)
            {
                Console.WriteLine("1. Список сохранений");
                Console.WriteLine("2. Просмотр сохранения");
                Console.WriteLine("3. Изменить сохранение");
                Console.WriteLine("4. Создать резервную копию");
                Console.WriteLine("5. Восстановить резервную копию");
                Console.WriteLine("6. Удалить сохранение");
                Console.WriteLine("7. Выход");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    for (int i = 0; i < entries.Count; i++)
                    {
                        Console.WriteLine($"{entries[i].Name} - {entries[i].File}");
                    }
                }
                else if (choice == "7")
                {
                    break;
                }
                else if (choice == "2" || choice == "3" || choice == "4" || choice == "5" || choice == "6")
                {
                    Console.Write("Введите имя сохранения: ");
                    SaveEntry entry = FindByName(entries, Console.ReadLine());
                    if (entry == null)
                    {
                        Console.WriteLine("Сохранение не найдено.");
                        continue;
                    }
                    if (choice == "2")
                    {
                        SaveData save = LoadSave(saves, entry);
                        if (save != null)
                            PrintSave(entry, save);
                    }
                    else if (choice == "3")
                    {
                        SaveData save = LoadSave(saves, entry);

                        if (save != null)
                        {
                            EditSave(save);
                            SaveGame(saves, entry, save);
                            entry.UpdatedAt = DateTime.Now;
                            SaveIndex(indexName, entries);
                        }
                    }
                    else if (choice == "4") 
                    {
                        CreateBackup(saves, backups, entry);
                    }
                    else if (choice == "5")
                    {   
                        RestoreBackup(saves, backups, entry);
                    }
                    else if (choice == "6")
                    {
                        DeleteSave(saves, indexName, entries, entry);
                    }
                }
                else
                {
                    Console.WriteLine("Неверный пункт меню.");
                } 
            }
        }
        internal static List<SaveEntry> LoadIndex(string indexPath)
        {
            if (!System.IO.File.Exists(indexPath))
            {
                Console.WriteLine("Файл index.json не найден.");
                return null;
            }
            try
            {
                string json = System.IO.File.ReadAllText(indexPath);
                return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
            }
            catch (JsonException)
            {
                Console.WriteLine("Ошибка чтения JSON индекса.");
                return null;
            }
            catch (IOException)
            {
                Console.WriteLine("Не удалось прочитать индекс.");
                return null;
            }
        }
        internal static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.File);
            if (!System.IO.File.Exists(path))
            {
                Console.WriteLine("Файл сохранения не найден.");
                return null;
            }
            try
            {
                string json = System.IO.File.ReadAllText(path);
                SaveData save = JsonConvert.DeserializeObject<SaveData>(json);

                if (save.Position == null)
                {
                    save.Position = new Position();
                }

                if (save.Inventory == null)
                {
                    save.Inventory = new List<string>();
                }
                return save;
            }
            catch (JsonException)
            {
                Console.WriteLine("Ошибка чтения JSON сохранения.");
                return null;
            }
            catch (IOException)
            {
                Console.WriteLine("Не удалось прочитать сохранение.");
                return null;
            }
        }
        internal static void PrintSave(SaveEntry entry, SaveData save)
        {
            Console.WriteLine("\nИмя: " + entry.Name);
            Console.WriteLine("Персонаж: " + save.Character);
            Console.WriteLine("Карта: " + save.Map);
            Console.WriteLine($"Координаты: {save.Position.X}, {save.Position.Y}");
            Console.WriteLine("Здоровье: " + save.Health);
            Console.WriteLine("Инвентарь: " + string.Join(", ", save.Inventory));
            Console.WriteLine("Дата изменения: " + entry.UpdatedAt);
        }
        internal static SaveEntry FindByName(List<SaveEntry> entries, string name)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (string.Equals(entries[i].Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return entries[i];
                }
            }
            return null;
        }
        internal static void EditSave(SaveData save)
        {
            Console.Write("Новая карта (enter - чтобы оставить (пропуск)): ");
            string map = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(map))
            {
                save.Map = map;
            }
            Console.Write("Новая координата X (enter - чтобы оставить (пропуск)): ");
            string xText = Console.ReadLine();
            if (int.TryParse(xText, out int x))
            {
                save.Position.X = x;
            }
            Console.Write("Новая координата Y (enter - чтобы оставить (пропуск)): ");
            string yText = Console.ReadLine();
            if (int.TryParse(yText, out int y))
            {
                save.Position.Y = y;
            }
            Console.Write("Новое здоровье (enter - чтобы оставить (пропуск)): ");
            string healthText = Console.ReadLine();
            if (int.TryParse(healthText, out int health) && health >= 0)
            {
                save.Health = health;
            }
            while (true)
            {
                Console.WriteLine("\nИнвентарь:");
                for (int i = 0; i < save.Inventory.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {save.Inventory[i]}");
                }
                Console.WriteLine("1. Добавить предмет");
                Console.WriteLine("2. Удалить предмет");
                Console.WriteLine("3. Закончить");
                Console.Write("Выбор: ");
                string choice = Console.ReadLine();
                if (choice == "1")
                {
                    Console.Write("Название предмета: ");
                    string item = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        save.Inventory.Add(item);
                    }
                }
                else if (choice == "2")
                {
                    Console.Write("Название предмета: ");
                    string item = Console.ReadLine();

                    if (!save.Inventory.Remove(item))
                    {
                        Console.WriteLine("Предмет не найден.");
                    }
                }
                else if (choice == "3")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный пункт.");
                }
            }
        }
        internal static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
        {
            string path = Path.Combine(savesDirectory, entry.File);
            string json = JsonConvert.SerializeObject(save, Formatting.Indented);
            System.IO.File.WriteAllText(path, json);
        }
        internal static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            JsonSerializerSettings settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                DateFormatString = "yyyy-MM-ddTHH:mm:ss"
            };
            string json = JsonConvert.SerializeObject(entries, settings);
            System.IO.File.WriteAllText(indexPath, json);
        }
        internal static void CreateBackup(
            string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string source = Path.Combine(savesDirectory, entry.File);
            string backup = Path.Combine(backupsDirectory, entry.File);
            if (!System.IO.File.Exists(source))
            {
                Console.WriteLine("Сохранение не найдено.");
                return;
            }
            System.IO.File.Copy(source, backup, true);
            Console.WriteLine("Резервная копия создана.");
        }
        internal static void RestoreBackup(
            string savesDirectory, string backupsDirectory, SaveEntry entry)
        {
            string backup = Path.Combine(backupsDirectory, entry.File);
            string save = Path.Combine(savesDirectory, entry.File);

            if (!System.IO.File.Exists(backup))
            {
                Console.WriteLine("Резервная копия не найдена.");
                return;
            }
            System.IO.File.Copy(backup, save, true);
            Console.WriteLine("Сохранение восстановлено.");
        }
        internal static void DeleteSave(
            string savesDirectory, string indexPath,
            List<SaveEntry> entries, SaveEntry entry)
        {
            string path = Path.Combine(savesDirectory, entry.File);

            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }
            else
            {
                Console.WriteLine("Файл уже отсутствует.");
            }
            entries.Remove(entry);
            SaveIndex(indexPath, entries);
            Console.WriteLine("Запись удалена.");
        }
    }
}