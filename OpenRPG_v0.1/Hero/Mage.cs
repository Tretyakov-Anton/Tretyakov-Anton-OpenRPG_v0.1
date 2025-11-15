namespace OpenRPG_v0._1;

public class Mage : Character
{
    private int _damage = 50;
    private int _health = 80;
    public override void Attack(Character Goal)
    {
        Console.WriteLine($"Атакует Маг по {Goal.Name()}");
        Goal.TakeDamage(_damage, this);
    }
    public override void TakeDamage(int damage, Character Goal)
    {
        _health-=damage;
        if (_health > 0)
        {
            Console.WriteLine($"У {Name()} осталось {Health()} здоровья");
        }
        else
        {
            Console.WriteLine($"{Name()} погиб, его одолел {Goal.Name()}");
        }
    }
    public override int Health()
    {
     
        return _health;
    }
    public override string Name()
    {
        return "Mage";
    }
    
}