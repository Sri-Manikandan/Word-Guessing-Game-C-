using System;
using System.Collections.Generic;
using WordGame.Exceptions;
using WordGame.Interfaces;
using WordGame.Models;

namespace WordGame{
    internal class Game{
        private int attempts;
        private string secretWord;
        private string difficulty;
        private string userName;
        private List<string> attemptComments;
        private List<string> oldguesses;

        private IWordProvider wordProvider;
        private IGuessValidator guessValidator;
        private IFeedbackGenerator feedbackGenerator;
        private IGameRepository gameRepository;


        public Game(IWordProvider wordProvider, IGuessValidator guessValidator, IFeedbackGenerator feedbackGenerator, IGameRepository gameRepository){
            this.wordProvider = wordProvider;
            this.guessValidator = guessValidator;
            this.feedbackGenerator = feedbackGenerator;
            this.gameRepository = gameRepository;
            attempts = 0;
            secretWord = string.Empty;
            difficulty = string.Empty;
            userName = string.Empty;
            oldguesses = new List<string>();
            attemptComments = new List<string>{"Genius!", "Excellent!", "Great job!", "Good work!", "Nice try!", "That was close!"};
        }

        public void Start(){
            Console.WriteLine("Welcome to the Word Guessing Game!!");
            do{
                Console.Write("Enter your name: ");
                userName = (Console.ReadLine() ?? "").Trim();
                if(string.IsNullOrEmpty(userName)){
                    Console.WriteLine("Name cannot be empty. Please enter your name.");
                }
            }while(string.IsNullOrEmpty(userName));
            Console.WriteLine($"Hello, {userName}!");
            string choice;
            do{
                Console.WriteLine("\n1. Play game");
                Console.WriteLine("2. View past scores");
                Console.WriteLine("3. Exit");
                Console.Write("Enter your choice: ");
                choice = (Console.ReadLine() ?? "").Trim();

                if(choice == "1"){
                    attempts = 0;
                    oldguesses.Clear();
                    secretWord = string.Empty;
                    difficulty = GetDifficulty();
                    secretWord = wordProvider.GetRandomWord(difficulty);
                    Play();
                } else if(choice == "2"){
                    ShowScores();
                } else if(choice != "3"){
                    Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.");
                }
            }while(choice != "3");
            Console.WriteLine("Thanks for playing!!!");
        }

        private void ShowScores(){
            List<GameResult> games = gameRepository.GetGames();
            if(games == null || games.Count == 0){
                Console.WriteLine("No past scores found.");
                return;
            }
            Console.WriteLine("\n--- Past Scores ---");
            foreach(GameResult g in games){
                Console.WriteLine(g);
            }
            Console.WriteLine("-------------------");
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
                    gameRepository.SaveGame(new GameResult(userName, attempts, secretWord, 0, difficulty, DateTime.Now));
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
            int score = CalculateScore();
            Console.WriteLine($"Your Score: {score} / 100");
            gameRepository.SaveGame(new GameResult(userName, attempts, secretWord, score, difficulty, DateTime.Now));
        }
    }
}
