using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public class Warrior : Character, IAttacker
    {
        public int Stamina { get; private set; }

        public bool CanAttack => Stamina >= 20;

        public Warrior(string name, int level) : base(name, level)
        {
            Stamina = 100;
        }

        public override string Describe()
        {
            return $"Guerriero: {Name} (Livello {Level})";
        }

        public int Attack()
        {
            if (!CanAttack)
                return 0;

            Stamina -= 20;
            return Level * 8;
        }

        public string GetActionDescription()
        {
            return $"{Name} carica il nemico con un colpo corpo a corpo!";
        }
    }
}