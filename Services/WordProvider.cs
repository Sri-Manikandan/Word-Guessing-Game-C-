using System;
using System.Collections.Generic;
using WordGame.Interfaces;

namespace WordGame.Services{
    internal class WordProvider : IWordProvider{
        private List<string> easyFiveLetterWords;
        private List<string> mediumFiveLetterWords;
        private List<string> hardFiveLetterWords;
        private Random random;
        private int index;

        public WordProvider(){
            easyFiveLetterWords = new List<string>{"HOUSE", "CHAIR", "BREAD", "LIGHT", "WATER"};
            mediumFiveLetterWords = new List<string>{"BRAVE", "CRISP", "GLOBE", "SHINY", "BLAST"};
            hardFiveLetterWords = new List<string>{"FROST", "DWARF", "GRASP", "PLUMB", "SWAMP"};
            random = new Random();
            index = 0;
        }

        public string GetRandomWord(string difficulty){
            switch(difficulty){
                case "easy":
                    index = random.Next(easyFiveLetterWords.Count);
                    return easyFiveLetterWords[index];
                case "medium":
                    index = random.Next(mediumFiveLetterWords.Count);
                    return mediumFiveLetterWords[index];
                case "hard":
                    index = random.Next(hardFiveLetterWords.Count);
                    return hardFiveLetterWords[index];
                default:
                    index = random.Next(easyFiveLetterWords.Count);
                    return easyFiveLetterWords[index];
            }
        }
    }
}
