using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Console;

namespace Micro_rpg
{
    internal class bee : Character
    {
        private bool HasPoisonSting;
        private ConsoleColor color;
       

        public bee(string name, int health, ConsoleColor color, bool hasPoison)
            : base(name, health, color, ArtAssets.Bee)
        {
            HasPoisonSting = hasPoison;
            
            
        }

        public void fly()
        {
            BackgroundColor = color;
            Write($" {Name} ");
            ResetColor();
            WriteLine(" takes to the air");
        }
        public void Sting()
        {
            BackgroundColor = color;
            Write($" {Name} ");
            ResetColor();
            WriteLine(" lunges forward with their ");
            if (HasPoisonSting) WriteLine("poison stinger");
            else WriteLine("Sharp stinger");
        }
        public override void Fight(Character otherCharacter)
        {
            
            ForegroundColor = Color;
            WriteLine($"Ant {Name} is fighting");
            ResetColor();
            int randmun = RandGenerator.Next(1, 101);
            if (randmun <= 50)
            {
                fly();
            }
            else
            {
                Sting();
            }
            
        }

    }
}
