using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;
namespace Micro_rpg
{
    internal class Character
    {
        public string Name { get; protected set; }
        public int Health { get; protected set; }
        public string TextArt { get; protected set; }
        public ConsoleColor Color { get; protected set; }
        public Random RandGenerator { get; protected set; }


        public Character(string name, int health, ConsoleColor color, string textArt)
        {
            Name = name;
            Health = health;
            Color = color;
            TextArt = textArt;
            RandGenerator = new Random();

        }

        public void DisplayInfo()
        {
            ForegroundColor = Color;
            WriteLine($"--- {Name} ---");
            WriteLine($"\n {TextArt} \n");
            WriteLine($"Health: {Health}");
            WriteLine("---");
            ResetColor();
        }

        public virtual void Fight(Character otherCharacter)
        {
            WriteLine("enemy is fighting");
        }
    }
}
