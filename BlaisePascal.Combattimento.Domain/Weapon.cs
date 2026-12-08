using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; protected set; }
        public int Durability { get; protected set; }

        public virtual bool CanAttack => Durability > 0;

        protected Weapon(string material, int durability)
        {
            Material = material;
            Durability = Math.Max(0, durability);
        }

        public abstract int Attack();
        public abstract string GetActionDescription();
    }
}