using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace HängaGubbe
{
    internal class Run
    {
        public static void RunProgram()
        {
                     
            //Initierar programmet
            Console.WriteLine("Låt oss spela Hänga Gubbe!");

            const int MaxMisses = 7;
            //Första loopen för att hantera om spelaren vill spela igen
            bool playAgain = true;
            while (playAgain)
            {
                
                int _misses = 0;
                List<char> _guessedLetters = new List<char>();
                string wordToGuess = Generator.GetRandomWord();
                bool IsSolved() => wordToGuess.All(c => _guessedLetters.Contains(c));

                //Andra loopen för själva spelet
                while (_misses < MaxMisses && !IsSolved())
                {
                    Console.WriteLine("Gissa en bokstav: ");
                    string userInput = Console.ReadLine();
                    //Felhantering om användare inte skriver in något
                    if (string.IsNullOrEmpty(userInput))
                    {
                        Console.WriteLine("Inmatningen får inte vara tom. Vänligen ange en bokstav.");
                        continue;
                    }
                    //Felhantering om användare skriver in samma bokstav igen
                    if (_guessedLetters.Contains(userInput[0]))
                    {
                        Console.WriteLine("Du har redan gissat på den bokstaven. Försök igen.");
                    }
                    //if-sats för att hantera giltiga gissningar
                    else if (userInput.Length == 1 && char.IsLetter(userInput[0]))
                    {
                        char guessedLetter = char.ToLower(userInput[0]);
                        //Lägger till gissningen i en lista över gissade bokstäver
                        _guessedLetters.Add(guessedLetter);
                        //Kollar om gissningen är rätt eller fel
                        if (wordToGuess.Contains(guessedLetter))
                        {
                            Console.WriteLine("Rätt gissning!");
                        }
                        //Om gissningen är fel ökar vi antalet fel och ritar gubben
                        else
                        {
                            _misses++;
                            Console.WriteLine($"Fel gissning! Du har {_misses} av {MaxMisses} fel.");
                            Graphics.Draw(_misses);
                        }
                        //Visar nuvarande status av ordet med gissade bokstäver
                        string currentStatus = string.Concat(wordToGuess.Select(c => _guessedLetters.Contains(c) ? c : '_'));
                        Console.WriteLine("Nuvarande status: " + currentStatus);


                    }
                }
                //Kollar om spelaren vann eller förlorade
                if (IsSolved())
                {
                    Console.WriteLine("Grattis! Du gissade rätt!");
                }
                else if (_misses >= MaxMisses)
                {
                    Console.WriteLine($"Slut på gissningar! Rätt ord var: {wordToGuess}");
                }

                //Ytterligare en while-loop för att se om spelaren vill spela igen och byter från ture till false ifall spelaren inte vill spela igen annars körs spelet igen
                while (true)
                {
                    Console.WriteLine("Vill du spela igen? y/n");
                    string answer = Console.ReadLine()?.Trim().ToLower();

                    if (answer == "y")
                    {
                        playAgain = true;
                        Console.Clear();
                        break;
                    }
                    else if (answer == "n")
                    {
                        playAgain = false;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Ogiltigt svar. Skriv 'y' för ja eller 'n' för nej.");
                    }
                }

            }
        }
    }
}

