namespace OpenRPG_v0._1;

public interface IItem
{
    public string Name { get; }
    public int Value { get; }
    public void Use(Character character);
    
}