using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Combattimento.Domain
{
     public class MagicStaff : Weapon
    {
        public string Element { get; set; }

        public MagicStaff(string material, string element) : base(material)
        {
            Element = element;
        }

        public override string Attack()
        {
            return $"Lancio di incantesimo di {Element} dal bastone in {Material}!";
        }

        public override string GetActionDescription()
        {
            return $"Il bastone magico in {Material} è pronto a lanciare un incantesimo di {Element}!";
        }
    }
}
