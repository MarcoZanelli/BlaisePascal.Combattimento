using BlaisePascal.Combattimento.Domain;

namespace BlaisePascal.Combattimento.Program
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creazione di un personaggio non combattente
            Character merchant = new Character("Barnaba il Mercante", 5);
            Console.WriteLine(merchant.Describe());
            Console.WriteLine(new string('-', 45));

            // Creazione del party da battaglia tramite l'interfaccia comune
            List<IAttacker> battleParty = new List<IAttacker>
            {
                new Sword("Acciaio", 95),
                new MagicStaff("Legno antico", "Fuoco"),
                new Warrior("Aragorn", 12)
            };

            Console.WriteLine("INIZIO TURNO DI BATTAGLIA:\n");

            // Simulazione del turno con Pattern Matching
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
