using ConsoleApp1;
using System;
using System.Globalization;
using System.IO;
namespace lab04
{
    public class Program
    {
        public static void Main()
        {
            string[] lines = File.ReadAllLines("event_server.log");
            LogEntry[] log = ParseLog(lines);
            int c = CountByLevel(log, "Error");
            Console.WriteLine(c);
            string status = GetServerStatus(log);
            Console.WriteLine(status);
            LogEntry[] level = FilterByLevel(log, "Error");
            for (int i = 0; i < level.Length; i++)
            {
                Console.WriteLine(level[i].Message);
                Console.WriteLine(level[i].Level);
                Console.WriteLine(level[i].Timestamp);
                Console.WriteLine(level[i].Category);
            }
        }
        public static LogEntry[] ParseLog(string[] lines)
        {
            LogEntry[] result = new LogEntry[lines.Length];
            for (int i = 0; i < lines.Length; i++)
            {
                LogEntry entry = new LogEntry();
                string line = lines[i];
                entry.Timestamp = DateTime.ParseExact(line.Substring(0, 23), "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                int openbracket = line.IndexOf("[");
                int closebracket = line.IndexOf("]");
                int namelevel = (closebracket - openbracket - 1);
                string level = line.Substring(openbracket + 1, namelevel);
                entry.Level = level;
                int secondobracket = line.IndexOf('[', closebracket);
                int secondcbracket = line.IndexOf(']', secondobracket);
                string category = line.Substring(secondobracket + 1, secondcbracket - secondobracket - 1);
                string message = line.Substring(secondcbracket + 2);
                entry.Message = message;
                entry.Category = category;
                result[i] = entry;
            }
            return result;
        }
        public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
        {
            int c = 0;
            int j = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Timestamp.Date == date.Date)
                {
                    c++;
                }
            }
            LogEntry[] result = new LogEntry[c];
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Timestamp.Date == date.Date)
                {
                    result[j] = entries[i];
                    j++;
                }
            }
            return result;
        }
        public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
        {
            int c = 0;
            int j = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                {
                    c++;
                }
            }
            LogEntry[] result = new LogEntry[c];
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Level == level)
                {
                    result[j] = entries[i];
                    j++;
                }
            }
            return result;
        }
        public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
        {
            int c = 0;
            int j = 0;
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Category == category)
                {
                    c++;
                }
            }
            LogEntry[] result = new LogEntry[c];
            for (int i = 0; i < entries.Length; i++)
            {
                if (entries[i].Category == category)
                {
                    result[j] = entries[i];
                    j++;
                }
            }
            return result;
        }
        public static LogEntry[] Search(LogEntry[] entries, string text)
        {
            int c = 0;
            int j = 0;
            for (int i = 0; i < entries.Length; ++i)
            {
                if (entries[i].Message.Contains(text, StringComparison.OrdinalIgnoreCase))
                {
                    ++c;
                }
            }
            LogEntry[] result = new LogEntry[c];
            for (int i = 0; i < entries.Length; ++i )
            {
                if (entries[i].Message.Contains(text, StringComparison.OrdinalIgnoreCase))
                {
                    result[j] = entries[i];
                    j++;
                }
            }
            return result;
        }
        public static int CountByLevel(LogEntry[] entries, string level)
        {
            int count = 0;
            for (int i = 0; i < entries.Length; ++i)
            {
                if (entries[i].Level == level)
                {
                    ++count;
                }
            }
            return count;
        }
        public static string GetServerStatus(LogEntry[] entries)
        {
            for (int i = 0; i < entries.Length; ++i)
            {
                if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
                {
                    return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
                }
            }
            if (CountByLevel(entries, "Error") > 0)
            {
                return ("Есть ошибки: требуется проверка");
            }
            else
            {
                return ("Сервер работает штатно");
            }
        }
    }   
}