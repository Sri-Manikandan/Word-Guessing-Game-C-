using System;
using System.Linq;
using WordGame.Exceptions;
using WordGame.Interfaces;

namespace WordGame.Services{
    internal class GuessValidator : IGuessValidator{
        public GuessValidator(){
        }

        public void ValidateGuess(string guessWord){
            if(string.IsNullOrEmpty(guessWord)){
                throw new InvalidGuessException("Guess word cannot be empty");
            }
            if(guessWord.Length != 5){
                throw new InvalidGuessException($"Guess word must be exactly 5 letters (got {guessWord.Length})");
            }
            if(guessWord.Any(char.IsDigit)){
                throw new InvalidGuessException("Guess word cannot contain numbers");
            }
            if(guessWord.Any(ch => !char.IsLetter(ch))){
                throw new InvalidGuessException("Guess word cannot contain special characters");
            }
        }
    }
}
