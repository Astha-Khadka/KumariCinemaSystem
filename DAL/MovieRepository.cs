using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class MovieRepository
    {
        public List<Movie> GetAllMovies()
        {
            List<Movie> movies = new List<Movie>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM MOVIE");
            foreach (DataRow row in dt.Rows)
            {
                movies.Add(new Movie {
                    MovieID = Convert.ToInt32(row["MOVIEID"]),
                    Title = (string)row["TITLE"],
                    MovieType = row["MOVIETYPE"] != DBNull.Value? (string)row["MOVIETYPE"] : string.Empty,
                    Duration = row["DURATION"] != DBNull.Value? Convert.ToInt32(row["DURATION"]) : 0,
                    Language = row["LANGUAGE"] != DBNull.Value? (string)row["LANGUAGE"] : string.Empty
                });
            }
            return movies;
        }

        public Movie GetMovieById(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM MOVIE WHERE MOVIEID = :id", new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Movie {
                    MovieID = Convert.ToInt32(row["MOVIEID"]),
                    Title = (string)row["TITLE"],
                    MovieType = row["MOVIETYPE"] != DBNull.Value? (string)row["MOVIETYPE"] : string.Empty,
                    Duration = row["DURATION"] != DBNull.Value? Convert.ToInt32(row["DURATION"]) : 0,
                    Language = row["LANGUAGE"] != DBNull.Value? (string)row["LANGUAGE"] : string.Empty
                };
            }
            return null;
        }

        public void InsertMovie(Movie movie)
        {
            string sql = "INSERT INTO MOVIE (MOVIEID, TITLE, MOVIETYPE, DURATION, LANGUAGE) " +
                         "VALUES ((SELECT NVL(MAX(MOVIEID),0)+1 FROM MOVIE), :title, :movieType, :duration, :language)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("title", movie.Title),
                new OracleParameter("movieType", movie.MovieType),
                new OracleParameter("duration", movie.Duration),
                new OracleParameter("language", movie.Language));
        }

        public void UpdateMovie(Movie movie)
        {
            string sql = "UPDATE MOVIE SET TITLE = :title, MOVIETYPE = :movieType, DURATION = :duration, LANGUAGE = :language WHERE MOVIEID = :id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("title", movie.Title),
                new OracleParameter("movieType", movie.MovieType),
                new OracleParameter("duration", movie.Duration),
                new OracleParameter("language", movie.Language),
                new OracleParameter("id", movie.MovieID));
        }

        public void DeleteMovie(int id)
        {
            try {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM TICKET WHERE SHOWID IN (SELECT SHOWID FROM SHOWTABLE WHERE MOVIEID = :id)", new OracleParameter("id", id));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM SHOWTABLE WHERE MOVIEID = :id", new OracleParameter("id", id));
                DatabaseHelper.ExecuteNonQuery("DELETE FROM MOVIE WHERE MOVIEID = :id", new OracleParameter("id", id));
            } catch (Exception ex) {
                throw new Exception("Error deleting movie: " + ex.Message);
            }
        }
    }
}

