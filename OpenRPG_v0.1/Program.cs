namespace OpenRPG_v0._1;

class Program
{
    static void Main(string[] args)
    {
        
        Mage mage = new Mage();
        Warrior warrior = new Warrior();
        Archer archer = new Archer();
        Random rnd = new Random();
        Character[] heroes = { mage, warrior, archer };
        while (heroes[0].Health() > 0 && heroes[1].Health() > 0 && heroes[2].Health() > 0)
        {
            int attackerIndex = rnd.Next(heroes.Length);
            int targetIndex = 2 - attackerIndex;
            heroes[attackerIndex].Attack(heroes[targetIndex]);
            if (heroes[0].Health() <= 0 || heroes[1].Health() <= 0 || heroes[2].Health() <= 0)
            {
                break;
            }
            
        }
    }
}