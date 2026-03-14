using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class ShowtimeRepository
    {
        private const string SelectQuery = @"
            SELECT s.SHOWID, s.SHOWTIME, s.SHOWDATE, s.FORMAT, s.MOVIEID, s.HALLID
            FROM SHOWTABLE s";

        public List<Showtime> GetAllShowtimes()
        {
            List<Showtime> list = new List<Showtime>();
            DataTable dt = DatabaseHelper.ExecuteQuery(SelectQuery);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRow(row));
            }
            return list;
        }

        public Showtime GetShowtimeById(int id)
        {
            string sql = SelectQuery + " WHERE s.SHOWID = :id";
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
                return MapRow(dt.Rows[0]);
            return null;
        }

        private Showtime MapRow(DataRow row)
        {
            return new Showtime
            {
                ShowtimeID = Convert.ToInt32(row["SHOWID"]),
                StartTime  = row["SHOWTIME"] != DBNull.Value ? (DateTime)row["SHOWTIME"] : DateTime.Now,
                MovieID    = row["MOVIEID"]  != DBNull.Value ? Convert.ToInt32(row["MOVIEID"]) : 0,
                HallID     = row["HALLID"]   != DBNull.Value ? Convert.ToInt32(row["HALLID"]) : 0
            };
        }

        public void InsertShowtime(Showtime show)
        {
            string sql = "INSERT INTO SHOWTABLE (SHOWID, SHOWTIME, SHOWDATE, MOVIEID, HALLID, FORMAT) " +
                         "VALUES ((SELECT NVL(MAX(SHOWID),0)+1 FROM SHOWTABLE), :shTime, :shDate, :movieId, :hallId, :fmt)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("shTime",  show.StartTime),
                new OracleParameter("shDate",  show.StartTime.Date),
                new OracleParameter("movieId", show.MovieID),
                new OracleParameter("hallId",  show.HallID),
                new OracleParameter("fmt",     "2D"));
        }

        public void UpdateShowtime(Showtime show)
        {
            string sql = "UPDATE SHOWTABLE SET SHOWTIME = :shTime, SHOWDATE = :shDate, " +
                         "MOVIEID = :movieId, HALLID = :hallId WHERE SHOWID = :id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("shTime",  show.StartTime),
                new OracleParameter("shDate",  show.StartTime.Date),
                new OracleParameter("movieId", show.MovieID),
                new OracleParameter("hallId",  show.HallID),
                new OracleParameter("id",      show.ShowtimeID));
        }

        public void DeleteShowtime(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM SHOWTABLE WHERE SHOWID = :id",
                new OracleParameter("id", id));
        }
    }
}

