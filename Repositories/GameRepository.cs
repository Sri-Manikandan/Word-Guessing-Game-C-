using System;
using Npgsql;
using WordGame.Models;
using WordGame.Interfaces;


namespace WordGame.Repositories{
    public class GameRepository : IGameRepository {
        private string _connectionString;
        NpgsqlConnection conn;
        NpgsqlCommand command;
        NpgsqlDataReader reader;
        
        public GameRepository(string connectionString = null){
            if(connectionString == null){
                _connectionString = DBHelper.connectionString;
            } else{
                _connectionString = connectionString;
            }
        }

        public void SaveGame(GameResult game){
            string sql = $"INSERT INTO games (user_name, attempts, secret_word, score, difficulty, date_played) values('{game.UserName}', '{game.Attempts}', '{game.SecretWord}', '{game.Score}', '{game.Difficulty}', '{game.DatePlayed:yyyy-MM-dd HH:mm:ss}')";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                int id = Convert.ToInt32(command.ExecuteScalar());
                game.Id = id;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
            } finally{
                conn.Close();
            }
            Console.WriteLine("Game saved successfully");
        }

        public List<GameResult> GetGames() {
            string sql = "SELECT * FROM games";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                reader = command.ExecuteReader();
                List<GameResult> games = new List<GameResult>();
                while(reader.Read()){
                    games.Add(new GameResult{
                        Id = Convert.ToInt32(reader["id"]),
                        UserName = reader["user_name"].ToString(),
                        Attempts = Convert.ToInt32(reader["attempts"]),
                        SecretWord = reader["secret_word"].ToString(),
                        Score = Convert.ToInt32(reader["score"]),
                        Difficulty = reader["difficulty"].ToString(),
                        DatePlayed = Convert.ToDateTime(reader["date_played"])
                    });
                }
                return games;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
                return null;
            } finally{
                conn.Close();
            }
        }

        public List<GameResult> GetGamesByDifficulty(string difficulty){
            string sql = $"SELECT * FROM games WHERE difficulty = '{difficulty}'";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                reader = command.ExecuteReader();
                List<GameResult> games = new List<GameResult>();
                while(reader.Read()){
                    games.Add(new GameResult{
                        Id = Convert.ToInt32(reader["id"]),
                        UserName = reader["user_name"].ToString(),
                        Attempts = Convert.ToInt32(reader["attempts"]),
                        SecretWord = reader["secret_word"].ToString(),
                        Score = Convert.ToInt32(reader["score"]),
                        Difficulty = reader["difficulty"].ToString(),
                        DatePlayed = Convert.ToDateTime(reader["date_played"])
                    });
                }
                return games;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
                return null;
            } finally{
                conn.Close();
            }
        }

        public List<GameResult> GetGamesByDate(DateTime date){
            string sql = $"SELECT * FROM games WHERE date_played = '{date}'";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                reader = command.ExecuteReader();
                List<GameResult> games = new List<GameResult>();
                while(reader.Read()){
                    games.Add(new GameResult{
                        Id = Convert.ToInt32(reader["id"]),
                        UserName = reader["user_name"].ToString(),
                        Attempts = Convert.ToInt32(reader["attempts"]),
                        SecretWord = reader["secret_word"].ToString(),
                        Score = Convert.ToInt32(reader["score"]),
                        Difficulty = reader["difficulty"].ToString(),
                        DatePlayed = Convert.ToDateTime(reader["date_played"])
                    });
                }
                return games;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
                return null;
            } finally{
                conn.Close();
            }
        }

        public List<GameResult> GetGamesByScore(int score){
            string sql = $"SELECT * FROM games WHERE score = '{score}'";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                reader = command.ExecuteReader();
                List<GameResult> games = new List<GameResult>();
                while(reader.Read()){
                    games.Add(new GameResult{
                        Id = Convert.ToInt32(reader["id"]),
                        UserName = reader["user_name"].ToString(),
                        Attempts = Convert.ToInt32(reader["attempts"]),
                        SecretWord = reader["secret_word"].ToString(),
                        Score = Convert.ToInt32(reader["score"]),
                        Difficulty = reader["difficulty"].ToString(),
                        DatePlayed = Convert.ToDateTime(reader["date_played"])
                    });
                }
                return games;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
                return null;
            } finally{
                conn.Close();
            }
        }

        public List<GameResult> GetGamesByAttempts(int attempts){
            string sql = $"SELECT * FROM games WHERE attempts = '{attempts}'";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                reader = command.ExecuteReader();
                List<GameResult> games = new List<GameResult>();
                while(reader.Read()){
                    games.Add(new GameResult{
                        Id = Convert.ToInt32(reader["id"]),
                        UserName = reader["user_name"].ToString(),
                        Attempts = Convert.ToInt32(reader["attempts"]),
                        SecretWord = reader["secret_word"].ToString(),
                        Score = Convert.ToInt32(reader["score"]),
                        Difficulty = reader["difficulty"].ToString(),
                        DatePlayed = Convert.ToDateTime(reader["date_played"])
                    });
                }
                return games;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
                return null;
            } finally{
                conn.Close();
            }
        }

        public List<GameResult> GetGamesByUserName(string userName){
            string sql = $"SELECT * FROM games WHERE user_name = '{userName}'";
            try{
                conn = new NpgsqlConnection(_connectionString);
                command = new NpgsqlCommand(sql, conn);
                conn.Open();
                reader = command.ExecuteReader();
                List<GameResult> games = new List<GameResult>();
                while(reader.Read()){
                    games.Add(new GameResult{
                        Id = Convert.ToInt32(reader["id"]),
                        UserName = reader["user_name"].ToString(),
                        Attempts = Convert.ToInt32(reader["attempts"]),
                        SecretWord = reader["secret_word"].ToString(),
                        Score = Convert.ToInt32(reader["score"]),
                        Difficulty = reader["difficulty"].ToString(),
                        DatePlayed = Convert.ToDateTime(reader["date_played"])
                    });
                }
                return games;
            } catch(Exception ex){
                Console.WriteLine(ex.Message);
                return null;
            } finally{
                conn.Close();
            }
        }
    }
}