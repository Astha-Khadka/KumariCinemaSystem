using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class HallRepository
    {
        public List<Hall> GetAllHalls()
        {
            List<Hall> halls = new List<Hall>();
            // Since we don't have a view or join yet, let's just get the halls.
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM HALL");
            foreach (DataRow row in dt.Rows)
            {
                halls.Add(new Hall {
                    HallID = Convert.ToInt32(row["HALLID"]),
                    HallNumber = row["HALLNUMBER"] != DBNull.Value ? (string)row["HALLNUMBER"] : string.Empty,
                    Capacity = row["CAPACITY"] != DBNull.Value ? Convert.ToInt32(row["CAPACITY"]) : 0,
                    Facilities = row["FACILITIES"] != DBNull.Value ? (string)row["FACILITIES"] : string.Empty,
                    TheatreID = row["THEATREID"] != DBNull.Value ? Convert.ToInt32(row["THEATREID"]) : 0
                });
            }
            return halls;
        }

        public Hall GetHallById(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM HALL WHERE HALLID = :id", new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Hall {
                    HallID = Convert.ToInt32(row["HALLID"]),
                    HallNumber = row["HALLNUMBER"] != DBNull.Value ? (string)row["HALLNUMBER"] : string.Empty,
                    Capacity = row["CAPACITY"] != DBNull.Value ? Convert.ToInt32(row["CAPACITY"]) : 0,
                    Facilities = row["FACILITIES"] != DBNull.Value ? (string)row["FACILITIES"] : string.Empty,
                    TheatreID = row["THEATREID"] != DBNull.Value ? Convert.ToInt32(row["THEATREID"]) : 0
                };
            }
            return null;
        }

        public void InsertHall(Hall hall)
        {
            string sql = "INSERT INTO HALL (HALLID, HALLNUMBER, CAPACITY, FACILITIES, THEATREID) " +
                         "VALUES ((SELECT NVL(MAX(HALLID),0)+1 FROM HALL), :hallNum, :capacity, :facilities, :theatreId)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("hallNum", hall.HallNumber),
                new OracleParameter("capacity", hall.Capacity),
                new OracleParameter("facilities", hall.Facilities),
                new OracleParameter("theatreId", hall.TheatreID));
        }

        public void UpdateHall(Hall hall)
        {
            string sql = "UPDATE HALL SET HALLNUMBER = :hallNum, CAPACITY = :capacity, FACILITIES = :facilities, THEATREID = :theatreId WHERE HALLID = :id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("hallNum", hall.HallNumber),
                new OracleParameter("capacity", hall.Capacity),
                new OracleParameter("facilities", hall.Facilities),
                new OracleParameter("theatreId", hall.TheatreID),
                new OracleParameter("id", hall.HallID));
        }

        public void DeleteHall(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM HALL WHERE HALLID = :id", new OracleParameter("id", id));
        }
    }
}

