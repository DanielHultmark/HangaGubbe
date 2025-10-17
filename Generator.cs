using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HängaGubbe
{
    //Här har jag skapat en klass som genererar ett slumpmässigt ord från en fördefinierad lista av ord.
    public static class Generator
    {
        public static Random _random = new Random();

        public static List<string> _wordList = new List<string>
        {
            "programmering",
            "dator",
            "utvecklare",
            "kodning",
            "algoritm",
            "funktion",
            "variabel",
            "kompilator",
            "debugging",
            "syntax"
        };
        //Metod som returnerar ett slumpmässigt valt ord från listan.
        public static string GetRandomWord()
        {
            int index = _random.Next(0,_wordList.Count);
            return _wordList[index];
        }
        
    }
}
