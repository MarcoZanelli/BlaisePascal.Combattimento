using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public class Sword : Weapon
    {
        public int BladeLength { get; set; }

        public Sword(string material, int bladeLength, int durability) : base(material, durability)
        {
            BladeLength = bladeLength;
        }

        public override int Attack()
        {
            if (!CanAttack)
                return 0;

            Durability = Math.Max(0, Durability - 10);
            return (BladeLength / 10) * 5;
        }

        public override string GetActionDescription()
        {
            return $"Fendente con spada in {Material} lunga {BladeLength} cm!";
        }
    }
}