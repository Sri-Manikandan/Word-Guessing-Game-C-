using System;
using WordGame.Interfaces;

namespace WordGame.Services{
    internal class FeedbackGenerator : IFeedbackGenerator{
        public FeedbackGenerator(){
        }

        public void GenerateFeedback(string guessWord, string secretWord){
            for(int i=0;i<5;i++){
                Console.Write($"{guessWord[i]} ");
            }
            Console.WriteLine();

            char[] result = new char[5];
            bool[] secretUsed = new bool[5];
            bool[] guessUsed = new bool[5];

            for(int i=0;i<5;i++){
                if(guessWord[i] == secretWord[i]){
                    result[i] = 'G';
                    secretUsed[i] = true;
                    guessUsed[i] = true;
                }
            }

            for(int i=0;i<5;i++){
                if(guessUsed[i]) continue;
                bool found = false;
                for(int j=0;j<5;j++){
                    if(!secretUsed[j] && guessWord[i] == secretWord[j]){
                        result[i] = 'Y';
                        secretUsed[j] = true;
                        found = true;
                        break;
                    }
                }
                if(!found) result[i] = 'X';
            }

            for(int i=0;i<5;i++){
                if(result[i] == 'G') Console.ForegroundColor = ConsoleColor.Green;
                else if(result[i] == 'Y') Console.ForegroundColor = ConsoleColor.Yellow;
                else Console.ForegroundColor = ConsoleColor.Red;
                Console.Write($"{result[i]} ");
                Console.ResetColor();
            }
            Console.WriteLine();
        }
    }
}