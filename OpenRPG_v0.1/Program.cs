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
            int targetIndex;
            do
            {
                targetIndex = rnd.Next(heroes.Length);
               
            } while (targetIndex == attackerIndex);       
            heroes[attackerIndex].Attack(heroes[targetIndex]);
            int aliveCount = 0;
            foreach (var hero in heroes)
                if (hero.Health() >0) aliveCount++;
            if (aliveCount < 2)
                break;

            
        }
        
        
    }
}