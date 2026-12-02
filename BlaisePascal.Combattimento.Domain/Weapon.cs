using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public abstract class Weapon : IAttacker
    {
        public string Material { get; protected set; }

        protected Weapon(string material)
        {
            Material = material;
        }

        public abstract string Attack();
    }
}
