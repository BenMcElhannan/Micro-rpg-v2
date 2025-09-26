using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Micro_rpg
{
    internal class player : Character
    {
        public player(string name, int health, ConsoleColor color)
            : base(name,health,color, ArtAssets.Player)
        {

        }
        public override void Fight(Character otherCharacter)
        {

            ForegroundColor = Color;
            WriteLine($"plater {Name} attacks {otherCharacter.Name}. ");
            ResetColor();

    }   }
}
