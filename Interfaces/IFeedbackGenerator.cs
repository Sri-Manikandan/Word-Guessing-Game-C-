namespace WordGame.Interfaces{
    internal interface IFeedbackGenerator{
        void GenerateFeedback(string guessWord, string secretWord);
    }
}
