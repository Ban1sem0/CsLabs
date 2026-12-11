
using NUnit.Framework;
using System;

[TestFixture]
public class ItemStackTests
{
    [Test]
    public void Constructor_CreatesStack()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.That(stack.Item, Is.EqualTo("Камень"));
        Assert.That(stack.Count, Is.EqualTo(25));
    }

    [Test]
    public void Constructor_InvalidCount_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new ItemStack("Камень", 0));
    }

    [Test]
    public void Add_CombinesStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 40);

        ItemStack result = first + second;

        Assert.That(result.Count, Is.EqualTo(65));
        Assert.That(result.Item, Is.EqualTo("Камень"));
    }

    [Test]
    public void Add_DifferentItems_ThrowsException()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 40);

        Assert.Throws<InvalidOperationException>(() =>
        {
            var result = first + second;
        });
    }

    [Test]
    public void Subtract_RemovesItems()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        ItemStack result = stack - 5;

        Assert.That(result.Count, Is.EqualTo(20));
    }

    [Test]
    public void Subtract_InvalidCount_ThrowsException()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.Throws<ArgumentException>(() =>
        {
            var result = stack - 25;
        });
    }

    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        var result = stack.Split(3);

        Assert.That(
            result.ConvertAll(x => x.Count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Split_InvalidParts_ThrowsException()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        Assert.Throws<ArgumentException>(() =>
            stack.Split(0));
    }

    [Test]
    public void Equal_IdenticalStacks_ReturnsTrue()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 25);

        Assert.That(first == second, Is.True);
    }

    [Test]
    public void NotEqual_DifferentStacks_ReturnsTrue()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 25);

        Assert.That(first != second, Is.True);
    }

    [Test]
    public void ToString_ReturnsStackInformation()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.That(stack.ToString(), Is.EqualTo("Камень x25"));
    }
}
