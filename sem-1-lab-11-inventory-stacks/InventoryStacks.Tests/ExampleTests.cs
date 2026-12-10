namespace InventoryStacks.Tests;

public class ItemStackTests
{
    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        ItemStack[] parts = stack.Split(3);

        Assert.That(parts.Length, Is.EqualTo(3));
        Assert.That(parts[0].Count, Is.EqualTo(4));
        Assert.That(parts[1].Count, Is.EqualTo(3));
        Assert.That(parts[2].Count, Is.EqualTo(3));
    }

    [Test]
    public void Split_RejectsMorePartsThanItems()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        try
        {
            stack.Split(11);
        }
        catch (ArgumentException)
        {
            return;
        }

        Assert.Fail("Нельзя разделить 10 предметов на 11 непустых стопок.");
    }

    [Test]
    public void Add_CombinesStacksOfSameItem()
    {
        ItemStack first = new ItemStack("Камень", 700);
        ItemStack second = new ItemStack("Камень", 500);

        ItemStack combined = first + second;

        Assert.That(combined.Item, Is.EqualTo("Камень"));
        Assert.That(combined.Count, Is.EqualTo(1200));
    }

    [Test]
    public void Add_RejectsStacksOfDifferentItems()
    {
        ItemStack first = new ItemStack("Камень", 10);
        ItemStack second = new ItemStack("Факел", 10);

        try
        {
            ItemStack combined = first + second;
            Assert.Fail($"Разные предметы объединились в стопку {combined}.");
        }
        catch (ArgumentException)
        {
            return;
        }
    }

    [Test]
    public void Equality_ComparesItemAndCount()
    {
        ItemStack first = new ItemStack("Камень", 10);
        ItemStack same = new ItemStack("Камень", 10);
        ItemStack differentCount = new ItemStack("Камень", 20);
        ItemStack differentItem = new ItemStack("Факел", 10);

        Assert.That(first == same, Is.True);
        Assert.That(first != same, Is.False);
        Assert.That(first == differentCount, Is.False);
        Assert.That(first != differentItem, Is.True);
    }

    [Test]
    public void Comparison_UsesCountForSameItem()
    {
        ItemStack smaller = new ItemStack("Камень", 10);
        ItemStack larger = new ItemStack("Камень", 20);

        Assert.That(smaller < larger, Is.True);
        Assert.That(larger > smaller, Is.True);
        Assert.That(smaller > larger, Is.False);
    }
}
