public class ItemStack
{
    public string Item { get; }
    public int Count { get; }
    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Название предмета не может быть пустым");
        }
        if (count <= 0)
        {
            throw new ArgumentException("Количество должно быть больше нуля");
        }
        Item = item;
        Count = count;
    }
    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException("Нельзя объединить разные предметы");
        }
        return new ItemStack(first.Item, first.Count + second.Count);
    }
    public static ItemStack operator -(ItemStack stack, int count)
    {
        if (count <= 0 || count >= stack.Count)
        {
            throw new ArgumentException("Недопустимое количество");
        }
        return new ItemStack(stack.Item, stack.Count - count);
    }
    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
        {
            throw new ArgumentException("Недопустимое количество частей");
        }
        List<ItemStack> result = new List<ItemStack>();
        int baseCount = Count / parts;
        int remainder = Count % parts;
        for (int i = 0; i < parts; i++)
        {
            int count = baseCount;
            if (i == 0)
            {
                count += remainder;
            }
            result.Add(new ItemStack(Item, count));
        }
        return result;
    }
    public static bool operator ==(ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }
        if (first is null || second is null)
        {
            return false;
        }
        return first.Item == second.Item && first.Count == second.Count;
    }
    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }
    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}
public class Program
{
    public static void Main()
    {
        List<ItemStack> stacks = new List<ItemStack>();
        if (File.Exists("stacks.txt"))
        {
            string[] lines = File.ReadAllLines("stacks.txt");
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                stacks.Add(new ItemStack(parts[0], int.Parse(parts[1])));
            }
        }
        while (true)
        {
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();
            try
            {
                if (choice == "0")
                {
                    break;
                }
                if (choice == "1")
                {
                    Console.Write("Название предмета: ");
                    string item = Console.ReadLine();
                    Console.Write("Количество: ");
                    int count = int.Parse(Console.ReadLine());
                    stacks.Add(new ItemStack(item, count));
                }
                else if (choice == "2")
                {
                    Console.Write("Номера двух стопок: ");
                    int first = int.Parse(Console.ReadLine()) - 1;
                    int second = int.Parse(Console.ReadLine()) - 1;
                    if (first == second)
                    {
                        throw new ArgumentException("Выберите две разные стопки");
                    }
                    ItemStack result = stacks[first] + stacks[second];
                    stacks[first] = result;
                    stacks.RemoveAt(second);
                }
                else if (choice == "3")
                {
                    Console.Write("Номер стопки: ");
                    int index = int.Parse(Console.ReadLine()) - 1;
                    Console.Write("На сколько частей разделить: ");
                    int parts = int.Parse(Console.ReadLine());
                    List<ItemStack> result = stacks[index].Split(parts);
                    stacks.RemoveAt(index);
                    stacks.AddRange(result);
                }
                else if (choice == "4")
                {
                    Console.Write("Номера двух стопок: ");
                    int first = int.Parse(Console.ReadLine()) - 1;
                    int second = int.Parse(Console.ReadLine()) - 1;
                    Console.WriteLine(stacks[first] == stacks[second] ? "Стопки одинаковые" : "Стопки разные");
                }
                else if (choice == "5")
                {
                    for (int i = 0; i < stacks.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {stacks[i]}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex.Message);
            }
        }
    }
}