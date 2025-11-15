namespace OpenRPG_v0._1;
public class Weapon : IItem
{
    public string Name { get; private set; }
    public int Value { get; private set; }

    public Weapon(string nameWeapon, int value)
    {
        Name = nameWeapon;
        Value = value;  
    }
    
    public void Use(Character character)
    {
        Console.WriteLine($"{character.Name()} атаковал при помощи {Name} с уроном {Value}");
        character.TakeDamage(Value, character);
    }
    
}