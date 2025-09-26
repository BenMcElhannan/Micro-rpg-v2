using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace Micro_rpg
{
    class Game
    {
        private player CurrentPlayer;
        private List<Character> Enemies;

        public Game()
        {
            

           ant steve = new ant("Steve", 100, ConsoleColor.Green, 3);

           ant bossMan = new ant(" Boss Man", 200, ConsoleColor.Magenta, 6);
           items LeafNinjaStar = new items("Leaf ninja star", 10);
            bossMan.PickUpItem(LeafNinjaStar);

           bee barryBenson = new bee("Barry Benson", 50, ConsoleColor.DarkYellow, true);

            Enemies = new List<Character>() { steve, bossMan, barryBenson };
        }

        
        public void Run()
        {
            WriteLine("##### Micro RPG #####\n");

            CurrentPlayer = new player("Phil", 50, ConsoleColor.DarkGreen);
            CurrentPlayer.DisplayInfo();

            CurrentPlayer.Fight(Enemies[0]);
            //Enemies[0].Fight(CurrentPlayer);

           


            WaitForKey();
        }

        private void WaitForKey()
        {
            WriteLine("Press any key to continue...");
            ReadKey(true);
        }
    }
}



        



    

    

