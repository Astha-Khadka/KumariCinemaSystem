using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class SeatRepository
    {
        public List<Seat> GetAllSeats()
        {
            List<Seat> list = new List<Seat>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM SEAT");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Seat {
                    SeatID = Convert.ToInt32(row["SEATID"]),
                    HallID = row["HALLID"] != DBNull.Value ? Convert.ToInt32(row["HALLID"]) : 0,
                    SeatRow = row["ROWNO"] != DBNull.Value ? (string)row["ROWNO"] : string.Empty,
                    SeatNumber = row["SEATNUMBER"] != DBNull.Value ? Convert.ToInt32(row["SEATNUMBER"]) : 0,
                    Status = row["SEATTYPE"] != DBNull.Value ? (string)row["SEATTYPE"] : string.Empty
                });
            }
            return list;
        }

        public Seat GetSeatById(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM SEAT WHERE SEATID = :id", new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Seat {
                    SeatID = Convert.ToInt32(row["SEATID"]),
                    HallID = Convert.ToInt32(row["HALLID"]),
                    SeatRow = (string)row["ROWNO"],
                    SeatNumber = Convert.ToInt32(row["SEATNUMBER"]),
                    Status = (string)row["SEATTYPE"]
                };
            }
            return null;
        }

        public void InsertSeat(Seat seat)
        {
            string sql = "INSERT INTO SEAT (SEATID, HALLID, ROWNO, SEATNUMBER, SEATTYPE) " +
                         "VALUES ((SELECT NVL(MAX(SEATID),0)+1 FROM SEAT), :hallId, :row, :num, :status)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("hallId", seat.HallID),
                new OracleParameter("row", seat.SeatRow),
                new OracleParameter("num", seat.SeatNumber),
                new OracleParameter("status", seat.Status));
        }

        public void UpdateSeat(Seat seat)
        {
            string sql = "UPDATE SEAT SET HALLID = :hallId, ROWNO = :row, SEATNUMBER = :num, SEATTYPE = :status WHERE SEATID = :id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("hallId", seat.HallID),
                new OracleParameter("row", seat.SeatRow),
                new OracleParameter("num", seat.SeatNumber),
                new OracleParameter("status", seat.Status),
                new OracleParameter("id", seat.SeatID));
        }

        public void DeleteSeat(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM SEAT WHERE SEATID = :id", new OracleParameter("id", id));
        }
    }
}

