using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro_rpg
{
    internal class items
    {
        public string Name { get; private set; }
        public int Quantity { get; private set; }

        public items(string name, int quantity)
        {
            Name = name;
            Quantity = quantity;
        }
    }
}
