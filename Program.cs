using WordGame;
using WordGame.Services;

namespace WordGame{
    internal class Program{
        public static void Main(string[] args){
            Game game = new Game(new WordProvider(), new GuessValidator(), new FeedbackGenerator());
            game.Start();
        }
    }
}
