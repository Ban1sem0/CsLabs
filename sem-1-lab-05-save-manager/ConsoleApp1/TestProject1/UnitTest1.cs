
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Newtonsoft.Json;
using NUnit.Framework;
using sem_1_lab_05_save_manager;
using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_05_save_manager.Tests
{
    public class UnitTest1
    {
        private string testDirectory;
        private string savesDirectory;
        private string backupsDirectory;
        private string indexPath;

        // Выполняется перед каждым тестом
        [SetUp]
        public void Setup()
        {
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString()
            );

            savesDirectory = Path.Combine(testDirectory, "saves");
            backupsDirectory = Path.Combine(testDirectory, "backups");
            indexPath = Path.Combine(testDirectory, "index.json");

            Directory.CreateDirectory(savesDirectory);
            Directory.CreateDirectory(backupsDirectory);
        }

        // Выполняется после каждого теста
        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(testDirectory))
            {
                Directory.Delete(testDirectory, true);
            }
        }

        // 1. Проверяем загрузку индекса
        [Test]
        public void LoadIndex_ReturnsEntries()
        {
            List<SaveEntry> entries = new List<SaveEntry>
            {
                new SaveEntry
                {
                    Name = "Основное",
                    File = "save-01.json",
                    UpdatedAt = DateTime.Now
                }
            };

            File.WriteAllText(
                indexPath,
                JsonConvert.SerializeObject(entries)
            );

            List<SaveEntry> result = Program.LoadIndex(indexPath);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Основное"));
        }

        // 2. Проверяем загрузку отсутствующего индекса
        [Test]
        public void LoadIndex_FileDoesNotExist_ReturnsNull()
        {
            string path = Path.Combine(testDirectory, "missing.json");

            List<SaveEntry> result = Program.LoadIndex(path);

            Assert.That(result, Is.Null);
        }

        // 3. Проверяем поиск существующего сохранения
        [Test]
        public void FindByName_SaveExists_ReturnsEntry()
        {
            List<SaveEntry> entries = new List<SaveEntry>
            {
                new SaveEntry
                {
                    Name = "Основное",
                    File = "save-01.json"
                }
            };

            SaveEntry result = Program.FindByName(entries, "основное");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Name, Is.EqualTo("Основное"));
        }

        // 4. Проверяем поиск отсутствующего сохранения
        [Test]
        public void FindByName_SaveDoesNotExist_ReturnsNull()
        {
            List<SaveEntry> entries = new List<SaveEntry>();

            SaveEntry result = Program.FindByName(
                entries,
                "Несуществующее"
            );

            Assert.That(result, Is.Null);
        }

        // 5. Проверяем загрузку игрового сохранения
        [Test]
        public void LoadSave_FileExists_ReturnsSaveData()
        {
            SaveEntry entry = new SaveEntry
            {
                Name = "Основное",
                File = "save-01.json"
            };

            SaveData save = new SaveData
            {
                Character = "Воин",
                Map = "Лес",
                Position = new Position { X = 10, Y = 20 },
                Health = 100,
                Inventory = new List<string> { "Меч", "Щит" }
            };

            string path = Path.Combine(savesDirectory, entry.File);

            File.WriteAllText(
                path,
                JsonConvert.SerializeObject(save)
            );

            SaveData result = Program.LoadSave(savesDirectory, entry);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Character, Is.EqualTo("Воин"));
            Assert.That(result.Map, Is.EqualTo("Лес"));
            Assert.That(result.Position.X, Is.EqualTo(10));
            Assert.That(result.Position.Y, Is.EqualTo(20));
            Assert.That(result.Health, Is.EqualTo(100));
            Assert.That(result.Inventory.Count, Is.EqualTo(2));
        }

        // 6. Проверяем загрузку отсутствующего сохранения
        [Test]
        public void LoadSave_FileDoesNotExist_ReturnsNull()
        {
            SaveEntry entry = new SaveEntry
            {
                Name = "Основное",
                File = "missing.json"
            };

            SaveData result = Program.LoadSave(savesDirectory, entry);

            Assert.That(result, Is.Null);
        }

        // 7. Проверяем запись игровых данных в файл
        [Test]
        public void SaveGame_CreatesJsonFile()
        {
            SaveEntry entry = new SaveEntry
            {
                Name = "Основное",
                File = "save-01.json"
            };

            SaveData save = new SaveData
            {
                Character = "Маг",
                Map = "Пустыня",
                Position = new Position { X = 5, Y = 15 },
                Health = 80,
                Inventory = new List<string> { "Посох" }
            };

            Program.SaveGame(savesDirectory, entry, save);

            string path = Path.Combine(savesDirectory, entry.File);

            Assert.That(File.Exists(path), Is.True);

            string json = File.ReadAllText(path);
            SaveData result = JsonConvert.DeserializeObject<SaveData>(json);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Character, Is.EqualTo("Маг"));
            Assert.That(result.Health, Is.EqualTo(80));
        }

        // 8. Проверяем запись индекса
        [Test]
        public void SaveIndex_CreatesIndexFile()
        {
            List<SaveEntry> entries = new List<SaveEntry>
            {
                new SaveEntry
                {
                    Name = "Основное",
                    File = "save-01.json",
                    UpdatedAt = DateTime.Now
                }
            };

            Program.SaveIndex(indexPath, entries);

            Assert.That(File.Exists(indexPath), Is.True);

            List<SaveEntry> result =
                JsonConvert.DeserializeObject<List<SaveEntry>>(
                    File.ReadAllText(indexPath)
                );

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].Name, Is.EqualTo("Основное"));
        }

        // 9. Проверяем создание резервной копии
        [Test]
        public void CreateBackup_CopiesSaveFile()
        {
            SaveEntry entry = new SaveEntry
            {
                Name = "Основное",
                File = "save-01.json"
            };

            string source = Path.Combine(savesDirectory, entry.File);
            string backup = Path.Combine(backupsDirectory, entry.File);

            File.WriteAllText(source, "Тестовое сохранение");

            Program.CreateBackup(savesDirectory, backupsDirectory, entry);

            Assert.That(File.Exists(backup), Is.True);
            Assert.That(
                File.ReadAllText(backup),
                Is.EqualTo("Тестовое сохранение")
            );
        }

        // 10. Проверяем восстановление резервной копии
        [Test]
        public void RestoreBackup_CopiesBackupToSaves()
        {
            SaveEntry entry = new SaveEntry
            {
                Name = "Основное",
                File = "save-01.json"
            };

            string save = Path.Combine(savesDirectory, entry.File);
            string backup = Path.Combine(backupsDirectory, entry.File);

            File.WriteAllText(backup, "Резервная копия");
            File.WriteAllText(save, "Старое сохранение");

            Program.RestoreBackup(savesDirectory, backupsDirectory, entry);

            Assert.That(
                File.ReadAllText(save),
                Is.EqualTo("Резервная копия")
            );
        }

        // 11. Проверяем удаление сохранения
        [Test]
        public void DeleteSave_RemovesFileAndEntry()
        {
            SaveEntry entry = new SaveEntry
            {
                Name = "Основное",
                File = "save-01.json"
            };

            List<SaveEntry> entries = new List<SaveEntry> { entry };

            string path = Path.Combine(savesDirectory, entry.File);

            File.WriteAllText(path, "Тестовое сохранение");

            Program.SaveIndex(indexPath, entries);

            Program.DeleteSave(
                savesDirectory,
                indexPath,
                entries,
                entry
            );

            Assert.That(File.Exists(path), Is.False);
            Assert.That(entries.Count, Is.EqualTo(0));

            List<SaveEntry> result =
                JsonConvert.DeserializeObject<List<SaveEntry>>(
                    File.ReadAllText(indexPath)
                );

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }
    }
}
