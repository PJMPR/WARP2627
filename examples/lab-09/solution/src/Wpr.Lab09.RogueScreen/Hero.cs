namespace Wpr.Lab09.RogueScreen;

public class Hero
{
    public Hero(
        string name,
        string className,
        string race,
        IReadOnlyList<string> skills,
        int health,
        int strength,
        int agility,
        int intelligence)
    {
        Name = name;
        ClassName = className;
        Race = race;
        Skills = skills;
        Health = health;
        Strength = strength;
        Agility = agility;
        Intelligence = intelligence;
    }

    public string Name { get; }
    public string ClassName { get; }
    public string Race { get; }
    public IReadOnlyList<string> Skills { get; }
    public int Health { get; }
    public int Strength { get; }
    public int Agility { get; }
    public int Intelligence { get; }

    public static Hero Create(
        string name,
        string className,
        string race,
        IReadOnlyList<string> skills)
    {
        return new Hero(
            name,
            className,
            race,
            skills,
            health: 20,
            strength: className == "Wojownik" ? 8 : 5,
            agility: className == "Łotrzyk" ? 8 : 5,
            intelligence: className == "Mag" ? 8 : 5);
    }
}
