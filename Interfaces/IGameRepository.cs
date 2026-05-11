using System;
using System.Collections.Generic;
using WordGame.Models;

namespace WordGame.Interfaces{
    public interface IGameRepository{
        void SaveGame(GameResult game);
        List<GameResult> GetGames();
        List<GameResult> GetGamesByDifficulty(string difficulty);
        List<GameResult> GetGamesByDate(DateTime date);
        List<GameResult> GetGamesByScore(int score);
        List<GameResult> GetGamesByAttempts(int attempts);
        List<GameResult> GetGamesByUserName(string userName);
    }
}