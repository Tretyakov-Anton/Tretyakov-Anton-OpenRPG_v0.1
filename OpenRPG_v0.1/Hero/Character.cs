namespace OpenRPG_v0._1;

public abstract class Character
{
    public abstract string Name();
    public abstract void Attack(Character Goal);
    public abstract void TakeDamage(int damage,Character Goal);
    public abstract int Health();
}