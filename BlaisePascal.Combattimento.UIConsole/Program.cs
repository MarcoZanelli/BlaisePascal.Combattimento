using BlaisePascal.Combattimento.Domain;

namespace BlaisePascal.Combattimento.Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Character merchant = new Character("Federico il chierico", 5);
            Console.WriteLine(merchant.Describe());
            Console.WriteLine(new string('-', 45));

            List<IAttacker> battleParty = new List<IAttacker>
            {
                new Sword("Acciaio", 95),
                new MagicStaff("Legno antico", "Fuoco"),
                new Warrior("Luciano", 12)
            };

            Console.WriteLine("INIZIO TURNO DI BATTAGLIA:\n");

            foreach (IAttacker attacker in battleParty)
            {
                if (attacker is Character character)
                {
                    Console.WriteLine(character.Describe());
                }
                else if (attacker is Weapon weapon)
                {
                    Console.WriteLine($"Arma animata (Materiale: {weapon.Material})");
                }

                Console.WriteLine($" -> Azione: {attacker.Attack()}\n");
            }
        }
    }

}
