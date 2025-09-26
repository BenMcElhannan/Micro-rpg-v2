using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Micro_rpg
{
    internal class ant : Character
    {
        private int ChargeDistance;
        private items CurrentItem;

        public ant(string name, int health, ConsoleColor color, int chargeDistance)
            : base(name, health, color, ArtAssets.ant)
        {
            ChargeDistance = chargeDistance;
        }

        public void PickUpItem(items item)
        {
            CurrentItem = item;
        }

        public void Charge()
        {
            BackgroundColor = Color;
            Write($" {Name}");
            ResetColor();
            WriteLine($"{Name} charges swiftly forward {ChargeDistance} inches!");

            if (CurrentItem != null)
            {
                WriteLine($"They are carrying a {CurrentItem.Name}");
            }
        }
        public void Bites()
        {
            BackgroundColor = Color;
            Write($" {Name}");
            ResetColor();
            WriteLine($"{Name} viscously bites!");
        }
        public override void Fight(Character otherCharacter)
        {
            ForegroundColor = Color;
            WriteLine($"Ant {Name} is fighting");
            ResetColor();
            int randmun = RandGenerator.Next(1, 101);
            if( randmun <= 25)
            {
                Charge();
            }
            else
            {
                Bites();
            }
            
        }
    }
}
