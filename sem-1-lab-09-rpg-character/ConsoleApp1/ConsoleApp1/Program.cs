using System;
using System.IO;
public class Program
{
    public static void Main()
    {
        string[] data = File.ReadAllText("character.txt").Split('|');
        Character player = new Character(data[0], data[1], int.Parse(data[2]),int.Parse(data[3]), 
            int.Parse(data[4]), int.Parse(data[5]), int.Parse(data[6]), int.Parse(data[7]));
        bool running = true;
        while (running)
        {
            Console.WriteLine("1 - Показать информацию о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        player.ShowInfo();
                        break;
                    case "2":
                        Console.Write("Введите количество урона: ");
                        player.TakeDamage(int.Parse(Console.ReadLine()));
                        break;
                    case "3":
                        Console.Write("Введите количество лечения: ");
                        player.Heal(int.Parse(Console.ReadLine()));
                        break;
                    case "4":
                        Console.Write("Введите количество опыта: ");
                        player.AddExperience(int.Parse(Console.ReadLine()));
                        break;
                    case "5":
                        Console.Write("Введите количество золота: ");
                        player.AddGold(int.Parse(Console.ReadLine()));
                        break;
                    case "6":
                        Console.Write("Введите количество золота: ");
                        player.SpendGold(int.Parse(Console.ReadLine()));
                        break;
                    case "7":
                        player.LevelUp();
                        Console.WriteLine("Уровень повышен");
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}