namespace RpgCharacter.Tests;

public class CharacterTests
{
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        Character character = CreateCharacter();

        character.TakeDamage(150);

        Assert.That(character.Health, Is.EqualTo(0));
        Assert.That(character.IsDead, Is.True);
    }

    [Test]
    public void RestoreHealth_DoesNotExceedMaximum()
    {
        Character character = CreateCharacter();
        character.TakeDamage(40);

        character.RestoreHealth(80);

        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void AddExperience_IncreasesExperience()
    {
        Character character = CreateCharacter();

        character.AddExperience(15);

        Assert.That(character.Experience, Is.EqualTo(15));
    }

    [Test]
    public void SetLevel_RejectsLowerLevel()
    {
        Character character = CreateCharacter();

        try
        {
            character.SetLevel(1);
        }
        catch (InvalidOperationException)
        {
            Assert.That(character.Level, Is.EqualTo(2));
            return;
        }

        Assert.Fail("Уменьшение уровня должно вызвать исключение.");
    }

    [Test]
    public void RemoveGold_AllowsSpendingEntireBalance()
    {
        Character character = CreateCharacter();

        character.RemoveGold(20);

        Assert.That(character.Gold, Is.EqualTo(0));
    }

    [Test]
    public void RemoveGold_RejectsSpendingMoreThanBalance()
    {
        Character character = CreateCharacter();

        try
        {
            character.RemoveGold(21);
        }
        catch (InvalidOperationException)
        {
            Assert.That(character.Gold, Is.EqualTo(20));
            return;
        }

        Assert.Fail("Попытка потратить больше золота должна вызвать исключение.");
    }

    private static Character CreateCharacter()
    {
        return new Character("Mage", "Маг", 100, 2, 0, 20, 10, 5);
    }
}
