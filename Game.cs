using System;
using System.Collections.Generic;
using WordGame.Exceptions;
using WordGame.Interfaces;

namespace WordGame{
    internal class Game{
        private int attempts;
        private string secretWord;
        private List<string> attemptComments;
        private List<string> oldguesses;

        private IWordProvider wordProvider;
        private IGuessValidator guessValidator;
        private IFeedbackGenerator feedbackGenerator;


        public Game(IWordProvider wordProvider, IGuessValidator guessValidator, IFeedbackGenerator feedbackGenerator){
            this.wordProvider = wordProvider;
            this.guessValidator = guessValidator;
            this.feedbackGenerator = feedbackGenerator;
            attempts = 0;
            secretWord = string.Empty;
            oldguesses = new List<string>();
            attemptComments = new List<string>{"Genius!", "Excellent!", "Great job!", "Good work!", "Nice try!", "That was close!"};
        }

        public void Start(){
            Console.WriteLine("Welcome to the Word Guessing Game!!");
            string replay;
            do{
                attempts = 0;
                oldguesses.Clear();
                secretWord = string.Empty;                              
                string difficulty = GetDifficulty();
                secretWord = wordProvider.GetRandomWord(difficulty);
                Play();
                Console.Write("Do you want to play again? (yes/no): ");
                replay = (Console.ReadLine() ?? "").Trim().ToLower();                                                                                                
            }while(replay == "yes");
            Console.WriteLine("Thanks for playing!!!");
        }

        private int CalculateScore(){
            return (6 - attempts) * 100 / 6;
        }

        private string GetDifficulty(){
            string difficulty;
            do{
                Console.Write("Enter the difficulty level (easy, medium, hard): ");
                difficulty = (Console.ReadLine() ?? "").Trim().ToLower();
                if(difficulty != "easy" && difficulty != "medium" && difficulty != "hard"){
                    Console.WriteLine("Invalid input. Please enter easy, medium, or hard.");
                }
            }while(difficulty != "easy" && difficulty != "medium" && difficulty != "hard");
            return difficulty;
        }

        private void Play(){
            while(attempts < 6){
                Console.Write("Enter your 5-Letter Guess Word: ");
                string guessWord = (Console.ReadLine() ?? "").Trim().ToUpper();

                try{
                    guessValidator.ValidateGuess(guessWord);
                }catch(InvalidGuessException e){
                    Console.WriteLine(e.Message);
                    Console.WriteLine($"You have {6 - attempts} attempts left");
                    continue;
                }
                if(oldguesses.Contains(guessWord)){
                    Console.WriteLine($"You already guessed {guessWord}. Try a different word.");
                    continue;
                }
                oldguesses.Add(guessWord);

                if(guessWord == secretWord){
                    PrintWin();
                    return;
                }

                feedbackGenerator.GenerateFeedback(guessWord, secretWord);

                attempts++;

                if(attempts == 6){
                    Console.WriteLine("You have run out of attempts.");
                    Console.WriteLine($"The secret word was {secretWord}");
                    Console.WriteLine("Your Score: 0 / 100");
                }else{
                    Console.WriteLine($"You have {6 - attempts} attempts left");
                }
            }
        }

        private void PrintWin(){
            ConsoleColor[] colors = {ConsoleColor.Green, ConsoleColor.Yellow, ConsoleColor.Magenta,ConsoleColor.Cyan, ConsoleColor.DarkYellow, ConsoleColor.Red };
            Console.ForegroundColor = colors[attempts];
            Console.WriteLine($"{attemptComments[attempts]}, Your Guess word is correct!!");
            Console.ResetColor();
            Console.WriteLine($"Your Score: {CalculateScore()} / 100");
        }
    }
}
