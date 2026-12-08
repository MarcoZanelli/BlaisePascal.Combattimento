using BlaisePascal.Combattimento.Domain;

namespace BlaisePascal.Combattimento.Program
{
    class Program
    {
        static void Main(string[] args)
        {
            List<IAttacker> battleParty = new List<IAttacker>
            {
                new Sword("Acciaio", 95, 100),                  
                new Sword("Ferro arrugginito", 60, 15),         
                new MagicStaff("Legno antico", "Fuoco", 50, 25),
                new MagicStaff("Cristallo", "Ghiaccio", 5, 60), 
                new Warrior("Aragorn", 12),                     
                new Warrior("Boromir", 10)                      
            };

            int totalBattleDamage = 0;

            for (int turn = 1; turn <= 3; turn++)
            {
                Console.WriteLine($"================ TURNO {turn} ================");
                int turnDamage = 0;

                foreach (IAttacker attacker in battleParty)
                {
                    string identity = attacker switch
                    {
                        Character c => c.Describe(),
                        Weapon w => $"Arma animata ({w.GetType().Name} in {w.Material})",
                        _ => "Attaccante sconosciuto"
                    };

                    if (attacker.CanAttack)
                    {
                        int damage = attacker.Attack();
                        turnDamage += damage;

                        Console.WriteLine($"[ATTACCO] {identity}");
                        Console.WriteLine($"   -> {attacker.GetActionDescription()}");
                        Console.WriteLine($"   -> Danno inflitto: {damage} HP\n");
                    }
                    else
                    {
                        Console.WriteLine($"[SALTATO] {identity} è esausto o rotto e non può attaccare!\n");
                    }
                }

                totalBattleDamage += turnDamage;
                Console.WriteLine($"--- Danno parziale Turno {turn}: {turnDamage} HP ---\n");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine($"DANNO TOTALE INFLITTO IN 3 TURNI: {totalBattleDamage} HP");
            Console.WriteLine("==========================================\n");

            int brokenWeaponsCount = 0;
            int totalWarriorStamina = 0;
            int warriorsCount = 0;

            foreach (IAttacker attacker in battleParty)
            {
                if (attacker is Weapon weapon && weapon.Durability == 0)
                {
                    brokenWeaponsCount++;
                }
                else if (attacker is Warrior warrior)
                {
                    totalWarriorStamina += warrior.Stamina;
                    warriorsCount++;
                }
            }

            Console.WriteLine("ANALISI POST-BATTAGLIA:");
            Console.WriteLine($"- Armi completamente rotte (Durability == 0): {brokenWeaponsCount}");

            if (warriorsCount > 0)
            {
                double averageStamina = (double)totalWarriorStamina / warriorsCount;
                Console.WriteLine($"- Media Stamina residua dei guerrieri: {averageStamina:F2}");
            }
            else
            {
                Console.WriteLine("- Nessun guerriero presente nel party per calcolare la media della Stamina.");
            }
        }
    }
}