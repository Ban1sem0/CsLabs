using ConsoleApp1;
using lab04;
using NUnit.Framework;
using System;

namespace lab04.Tests
{
    public class UnitTest1
    {
        // Вспомогательный метод для создания тестовых записей
        private LogEntry CreateEntry(
            string level,
            string category,
            string message,
            DateTime timestamp)
        {
            return new LogEntry
            {
                Level = level,
                Category = category,
                Message = message,
                Timestamp = timestamp
            };
        }

        // 1. Проверка ParseLog
        [Test]
        public void ParseLog_ParsesCorrectly()
        {
            string[] lines =
            {
                "2026-09-02 09:03:42.113 [Fatal][Server] Сервер остановлен"
            };

            LogEntry[] result = Program.ParseLog(lines);

            Assert.That(result.Length, Is.EqualTo(1));
            Assert.That(result[0].Level, Is.EqualTo("Fatal"));
            Assert.That(result[0].Category, Is.EqualTo("Server"));
            Assert.That(result[0].Message, Is.EqualTo("Сервер остановлен"));
            Assert.That(result[0].Timestamp,
                Is.EqualTo(new DateTime(2026, 9, 2, 9, 3, 42, 113)));
        }

        // 2. Проверка фильтрации по дате
        [Test]
        public void FilterByDate_ReturnsOnlyMatchingDate()
        {
            LogEntry[] entries =
            {
                CreateEntry("Info", "Server", "Первое", new DateTime(2026, 9, 1)),
                CreateEntry("Error", "Database", "Второе", new DateTime(2026, 9, 2)),
                CreateEntry("Info", "Server", "Третье", new DateTime(2026, 9, 2))
            };

            LogEntry[] result = Program.FilterByDate(
                entries, new DateTime(2026, 9, 2));

            Assert.That(result.Length, Is.EqualTo(2));
        }

        // 3. Проверка фильтрации по уровню
        [Test]
        public void FilterByLevel_ReturnsOnlyMatchingLevel()
        {
            LogEntry[] entries =
            {
                CreateEntry("Info", "Server", "Первое", DateTime.Now),
                CreateEntry("Error", "Server", "Второе", DateTime.Now),
                CreateEntry("Error", "Database", "Третье", DateTime.Now)
            };

            LogEntry[] result = Program.FilterByLevel(entries, "Error");

            Assert.That(result.Length, Is.EqualTo(2));

            foreach (LogEntry entry in result)
            {
                Assert.That(entry.Level, Is.EqualTo("Error"));
            }
        }

        // 4. Проверка фильтрации по категории
        [Test]
        public void FilterByCategory_ReturnsOnlyMatchingCategory()
        {
            LogEntry[] entries =
            {
                CreateEntry("Info", "Server", "Первое", DateTime.Now),
                CreateEntry("Error", "Database", "Второе", DateTime.Now),
                CreateEntry("Warning", "Server", "Третье", DateTime.Now)
            };

            LogEntry[] result = Program.FilterByCategory(entries, "Server");

            Assert.That(result.Length, Is.EqualTo(2));

            foreach (LogEntry entry in result)
            {
                Assert.That(entry.Category, Is.EqualTo("Server"));
            }
        }

        // 5. Проверка поиска без учёта регистра
        [Test]
        public void Search_FindsTextIgnoringCase()
        {
            LogEntry[] entries =
            {
                CreateEntry("Info", "Server", "Сервер запущен", DateTime.Now),
                CreateEntry("Error", "Server", "Ошибка подключения", DateTime.Now),
                CreateEntry("Info", "Database", "СЕРВЕР отвечает", DateTime.Now)
            };

            LogEntry[] result = Program.Search(entries, "сервер");

            Assert.That(result.Length, Is.EqualTo(2));
        }

        // 6. Проверка подсчёта записей
        [Test]
        public void CountByLevel_ReturnsCorrectCount()
        {
            LogEntry[] entries =
            {
                CreateEntry("Error", "Server", "Первое", DateTime.Now),
                CreateEntry("Info", "Server", "Второе", DateTime.Now),
                CreateEntry("Error", "Database", "Третье", DateTime.Now)
            };

            int result = Program.CountByLevel(entries, "Error");

            Assert.That(result, Is.EqualTo(2));
        }

        // 7. Проверка штатной работы
        [Test]
        public void GetServerStatus_ReturnsNormalWhenNoErrors()
        {
            LogEntry[] entries =
            {
                CreateEntry("Info", "Server", "Сервер запущен", DateTime.Now)
            };

            string result = Program.GetServerStatus(entries);

            Assert.That(result, Is.EqualTo("Сервер работает штатно"));
        }

        // 8. Проверка обычной ошибки
        [Test]
        public void GetServerStatus_ReturnsWarningWhenErrorExists()
        {
            LogEntry[] entries =
            {
                CreateEntry("Error", "Database", "Ошибка БД", DateTime.Now)
            };

            string result = Program.GetServerStatus(entries);

            Assert.That(result, Is.EqualTo("Есть ошибки: требуется проверка"));
        }

        // 9. Проверка приоритета критической ошибки
        [Test]
        public void GetServerStatus_ReturnsCriticalWhenFatalServerExists()
        {
            LogEntry[] entries =
            {
                CreateEntry("Error", "Database", "Ошибка БД", DateTime.Now),
                CreateEntry("Fatal", "Server", "Сервер остановлен", DateTime.Now)
            };

            string result = Program.GetServerStatus(entries);

            Assert.That(result,
                Is.EqualTo("КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен"));
        }
    }
}