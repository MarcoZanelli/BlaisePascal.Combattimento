using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public class Sword : Weapon
    {
        public int BladeLength { get; set; }

        public Sword(string material, int bladeLength) : base(material)
        {
            BladeLength = bladeLength;
        }

        public override string Attack()
        {
            return $"Fendente con spada in {Material} lunga {BladeLength} cm!";
        }

        
        public override string GetActionDescription()
        {
            return $"La spada in {Material} è pronta per l'attacco!";
        }
    }
}
