using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HängaGubbe
{
    internal class Graphics
    {
        // Metod för att rita hänga gubbe baserat på antal felaktiga gissningar (AI genererad)
        public static void Draw(int misses)
        {
            string[] stages = new string[]
            {
            
            @"
  +---+
  |   |
      |
      |
      |
      |
=========",
            
            @"
  +---+
  |   |
  O   |
      |
      |
      |
=========",
            
            @"
  +---+
  |   |
  O   |
  |   |
      |
      |
=========",
            
            @"
  +---+
  |   |
  O   |
 /|   |
      |
      |
=========",
            
            @"
  +---+
  |   |
  O   |
 /|\  |
      |
      |
=========",
            
            @"
  +---+
  |   |
  O   |
 /|\  |
 /    |
      |
=========",
            
            @"
  +---+
  |   |
  O   |
 /|\  |
 / \  |
      |
=========",
            
            @"
  +---+
  |   |
 [O]  |
 /|\  |
 / \  |
      |
========="
            };

            
            int index = Math.Min(misses, stages.Length - 1);
            Console.WriteLine(stages[index]);
        }
    }
}
