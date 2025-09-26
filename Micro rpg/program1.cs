using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro_rpg
{
    internal class program1
    {
        static void Main(string[] args)
        {
            Console.Title = "Micro RPG";

            Game  myGame = new Game();
            myGame.Run();

        }
    }
}
