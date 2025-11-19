namespace OpenRPG_v0._1;

public class ItemFactory
{
    public Item CreateItem(ItemType type)
    {
        if (type == ItemType.Helmet)
        {
            return new Helmet();
        }
        else if (type == ItemType.Chestplate)
        {
            return new Chestplate();
        }
        else if (type == ItemType.Boots)
        {
            return new Boots();
        }
        else
        {
            throw new System.ArgumentOutOfRangeException(nameof(type), "Неизвестный тип предмета");
        }
    }
}