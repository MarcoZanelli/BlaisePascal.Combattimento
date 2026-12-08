using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
    public class MagicStaff : Weapon
    {
        public string Element { get; set; }
        public int Mana { get; private set; }

        public override bool CanAttack => Durability > 0 && Mana >= 15;

        public MagicStaff(string material, string element, int durability, int mana) : base(material, durability)
        {
            Element = element;
            Mana = Math.Max(0, mana);
        }

        public override int Attack()
        {
            if (!CanAttack)
                return 0;

            Durability = Math.Max(0, Durability - 5);
            Mana -= 15;

            return Element == "Fuoco" ? 40 : 25;
        }

        public override string GetActionDescription()
        {
            return $"Lancio di incantesimo di {Element} dal bastone in {Material}!";
        }
    }
}