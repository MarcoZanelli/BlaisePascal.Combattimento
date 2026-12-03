using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; protected set; }

        protected Weapon(string material, int durability)
        {
            Material = material;

            Durability = durability;
        }

        public virtual bool canAttack => Durability > 0;

        public abstract string Attack();

        public abstract string GetActionDescription();

        public int Durability
        {
            get; 
            protected set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("La durabilità non può essere negativa.");
                }
                else
                {
                    Durability = value;
                }
            }
        }


    }
}
