using System;
using System.IO;
public struct Position
{
    public int X;
    public int Y;
    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}
public struct Cell
{
    public char Type;
    public Cell(char type)
    {
        Type = type;
    }
}
public struct Player
{
    public Position Position;
    public Player(Position position)
    {
        Position = position;
    }
}
public class MapSnapshot
{
    public Cell[,] Cells;
    public Position PlayerPosition;
    public MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
    }
}
public class Map
{
    private Cell[,] cells;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public Player Player { get; private set; }
    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        cells = new Cell[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                cells[y, x] = new Cell('.');
            }
        }
        Player = new Player(new Position(1, 1));
    }
    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);
        Map map = new Map(width, height);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];
                if (symbol == 'P')
                {
                    map.Player = new Player(new Position(x, y));
                    map.cells[y, x] = new Cell('.');
                }
                else if (symbol == '~')
                {
                    map.cells[y, x] = new Cell('W');
                }
                else
                {
                    map.cells[y, x] = new Cell(symbol);
                }
            }
        }
        return map;
    }
    public void SetCell(Position position, char type)
    {
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
        {
            Console.WriteLine("Координаты находятся за пределами карты.");
            return;
        }
        if (type == 'P')
        {
            Console.WriteLine("Нельзя установить игрока как тип какой-то клетки.");
            return;
        }
        cells[position.Y, position.X] = new Cell(type);
    }
    public void MovePlayer(Position position)
    {
        if (position.X < 0 || position.X >= Width ||
            position.Y < 0 || position.Y >= Height)
        {
            Console.WriteLine("Нельзя переместить игрока за пределы карты.");
            return;
        }
        if (cells[position.Y, position.X].Type == '#')
        {
            Console.WriteLine("Нельзя пройти через стену.");
            return;
        }
        Player = new Player(position);
    }
    public void Show()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    char symbol = cells[y, x].Type;

                    if (symbol == 'W')
                    {
                        Console.Write('~');
                    }
                    else
                    {
                        Console.Write(symbol);
                    }
                }
            }
            Console.WriteLine();
        }
    }
    public MapSnapshot CreateSnapshot()
    {
        Cell[,] copy = (Cell[,])cells.Clone();

        return new MapSnapshot(copy, Player.Position);
    }
    public void Restore(MapSnapshot snapshot)
    {
        cells = (Cell[,])snapshot.Cells.Clone();
        Player = new Player(snapshot.PlayerPosition);
    }
}
public class Program
{
    public static void Main()
    {
        Map map = Map.Load("map.txt");
        MapSnapshot snapshot = null;
        while (true)
        {
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Создать новую карту");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите команду: ");
            string command = Console.ReadLine();
            if (command == "0")
            {
                break;
            }
            else if (command == "1")
            {
                map.Show();
            }
            else if (command == "2")
            {
                Console.Write("Введите X: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Введите Y: ");
                int y = int.Parse(Console.ReadLine());
                Console.WriteLine("1 - Земля (.)");
                Console.WriteLine("2 - Стена (#)");
                Console.WriteLine("3 - Вода (W)");
                Console.WriteLine("4 - Лава (^)");
                Console.Write("Выберите тип клетки: ");
                int type = int.Parse(Console.ReadLine());
                char symbol = '.';
                if (type == 2)
                {
                    symbol = '#';
                }
                else if (type == 3)
                {
                    symbol = 'W';
                }
                else if (type == 4)
                {
                    symbol = '^';
                }
                else if (type != 1)
                {
                    Console.WriteLine("Неверный тип клетки.");
                    continue;
                }
                map.SetCell(new Position(x, y), symbol);
            }
            else if (command == "3")
            {
                Console.Write("Введите X: ");
                int x = int.Parse(Console.ReadLine());
                Console.Write("Введите Y: ");
                int y = int.Parse(Console.ReadLine());
                map.MovePlayer(new Position(x, y));
            }
            else if (command == "4")
            {
                snapshot = map.CreateSnapshot();
                Console.WriteLine("Снимок карты создан.");
            }
            else if (command == "5")
            {
                if (snapshot == null)
                {
                    Console.WriteLine("Сначала создайте снимок карты.");
                }
                else
                {
                    map.Restore(snapshot);
                    Console.WriteLine("Карта восстановлена.");
                }
            }
            else if (command == "6")
            {
                Console.Write("Введите ширину карты: ");
                int width = int.Parse(Console.ReadLine());
                Console.Write("Введите высоту карты: ");
                int height = int.Parse(Console.ReadLine());
                if (width <= 0 || height <= 0)
                {
                    Console.WriteLine("Размеры должны быть положительными.");
                    continue;
                }
                map = new Map(width, height);
                snapshot = null;
                Console.WriteLine("Новая карта создана.");
            }
            else
            {
                Console.WriteLine("Неизвестная команда.");
            }
        }
    }
}