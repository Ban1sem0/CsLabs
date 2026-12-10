
using NUnit.Framework;
using System;

[TestFixture]
public class CharacterTests
{
    private Character character;

    [SetUp]
    public void Setup()
    {
        character = new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5);
    }

    [Test]
    public void Constructor_CreatesCharacter()
    {
        Assert.That(character.Name, Is.EqualTo("Aria"));
        Assert.That(character.Health, Is.EqualTo(100));
        Assert.That(character.Level, Is.EqualTo(1));
        Assert.That(character.Gold, Is.EqualTo(50));
    }

    [Test]
    public void TakeDamage_ReducesHealth()
    {
        character.TakeDamage(30);

        Assert.That(character.Health, Is.EqualTo(70));
    }

    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        character.TakeDamage(150);

        Assert.That(character.Health, Is.EqualTo(0));
    }

    [Test]
    public void TakeDamage_NegativeDamage_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            character.TakeDamage(-10));
    }

    [Test]
    public void Heal_RestoresHealth()
    {
        character.TakeDamage(40);
        character.Heal(20);

        Assert.That(character.Health, Is.EqualTo(80));
    }

    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        character.Heal(50);

        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void Heal_NegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            character.Heal(-10));
    }

    [Test]
    public void AddExperience_IncreasesExperience()
    {
        character.AddExperience(100);

        Assert.That(character.Experience, Is.EqualTo(100));
    }

    [Test]
    public void AddExperience_NegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            character.AddExperience(-10));
    }

    [Test]
    public void LevelUp_IncreasesLevel()
    {
        character.LevelUp();

        Assert.That(character.Level, Is.EqualTo(2));
    }

    [Test]
    public void AddGold_IncreasesGold()
    {
        character.AddGold(100);

        Assert.That(character.Gold, Is.EqualTo(150));
    }

    [Test]
    public void SpendGold_ReducesGold()
    {
        character.SpendGold(20);

        Assert.That(character.Gold, Is.EqualTo(30));
    }

    [Test]
    public void SpendGold_MoreThanAvailable_ThrowsException()
    {
        Assert.Throws<InvalidOperationException>(() =>
            character.SpendGold(100));
    }

    [Test]
    public void SpendGold_NegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            character.SpendGold(-10));
    }

    [Test]
    public void AddGold_NegativeAmount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            character.AddGold(-10));
    }

    [Test]
    public void Constructor_EmptyName_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Character("", "Mage", 100, 1, 0, 50, 12, 5));
    }

    [Test]
    public void Constructor_InvalidCharacteristics_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Character("Aria", "Mage", -100, 1, 0, 50, 12, 5));
    }
}
