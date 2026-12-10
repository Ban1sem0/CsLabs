using System;
public class Character
{
    private readonly string _name;
    private readonly string _characterClass;
    private readonly int _maxHealth;
    private readonly int _strength;
    private readonly int _defense;
    public string Name => _name;
    public string CharacterClass => _characterClass;
    public int MaxHealth => _maxHealth;
    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength => _strength;
    public int Defense => _defense;
    public Character(string name, string characterClass, int maxHealth, int level, int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс не может быть пустым");
        }
        if (maxHealth <= 0 || level < 1 || experience < 0 || gold < 0 || strength < 0 || defense < 0)
        {
            throw new ArgumentException("Некорректные характеристики");
        }
        _name = name;
        _characterClass = characterClass;
        _maxHealth = maxHealth;
        _strength = strength;
        _defense = defense;
        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
    }
    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Урон не может быть отрицательным");
        }
        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
    }
    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Лечение не может быть отрицательным");
        }
        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }
    public void AddExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Опыт не может быть отрицательным");
        }
        if (Experience + amount >= 100)
        {
            Level = Level + (Experience + amount) / 100;
            Experience = (Experience + amount) % 100;
        }
        else
        {
            Experience += amount;
        }
    }
    public void LevelUp()
    {
        Level++;
    }
    public void AddGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество золота не может быть отрицательным");
        }
        Gold += amount;
    }
    public void SpendGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество золота не может быть отрицательным");
        }
        if (amount > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота");
        }
        Gold -= amount;
    }
    public void ShowInfo()
    {
        Console.WriteLine("----Информация о персонаже----:");
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Класс: {CharacterClass}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Опыт: {Experience}");
        Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
        Console.WriteLine($"Золото: {Gold}");
        Console.WriteLine($"Сила: {Strength}");
        Console.WriteLine($"Защита: {Defense}");
        Console.WriteLine("----------------------------");
    }
}