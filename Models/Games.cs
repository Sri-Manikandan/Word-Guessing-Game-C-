using System;

namespace WordGame.Models {
    public class GameResult {
        public int Id { get; set; }
        public string UserName { get; set; }
        public int Attempts { get; set; }
        public string SecretWord { get; set; }
        public int Score { get; set; }
        public string Difficulty { get; set; }
        public DateTime DatePlayed { get; set; }

        public GameResult() { }

        public GameResult(string userName, int attempts, string secretWord, int score, string difficulty, DateTime datePlayed) {
            UserName = userName;
            Attempts = attempts;
            SecretWord = secretWord;
            Score = score;
            Difficulty = difficulty;
            DatePlayed = datePlayed;
        }

        public override string ToString() {
            return $"Id: {Id} | UserName: {UserName} | Date: {DatePlayed:dd/MM/yyyy} | Word: {SecretWord} | Attempts: {Attempts} | Score: {Score} | Difficulty: {Difficulty}";
        }
    }
}