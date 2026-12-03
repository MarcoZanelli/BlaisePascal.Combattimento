using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public class Warrior : Character , IAttacker
    {
        public Warrior(string name, int level) : base(name, level)
        {
        }

        public override string Describe()
        {
            return $"Guerriero: {Name} (Livello {Level})";
        }

        public string Attack()
        {
            return $"{Name} carica il nemico con un colpo corpo a corpo!";
        }


        public string GetActionDescription()
        {
            return $"{Name} si prepara a combattere!";
        }
    }
}
