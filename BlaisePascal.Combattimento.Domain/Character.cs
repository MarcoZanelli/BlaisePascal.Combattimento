using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public class Character
    {
        public string Name { get; private set; }
        public int Level { get; private set; }

        public Character(string name, int level)
        {
            Name = name;
            Level = level;
        }

        public virtual string Describe()
        {
            return $"Personaggio: {Name} (Livello {Level})";
        }
    } 
}
