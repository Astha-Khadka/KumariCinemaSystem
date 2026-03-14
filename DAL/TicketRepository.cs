using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class TicketRepository
    {
        public List<Ticket> GetAllTickets()
        {
            List<Ticket> list = new List<Ticket>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM TICKET");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Ticket {
                    TicketID = Convert.ToInt32(row["TICKETID"]),
                    ShowtimeID = row["SHOWID"] != DBNull.Value ? Convert.ToInt32(row["SHOWID"]) : 0,
                    UserID = row["USERID"] != DBNull.Value ? Convert.ToInt32(row["USERID"]) : 0,
                    BookingDate = row["ISSUEDATE"] != DBNull.Value ? (DateTime)row["ISSUEDATE"] : DateTime.Now,
                    SeatNumber = row["SEATNUMBER"] != DBNull.Value ? Convert.ToInt32(row["SEATNUMBER"]) : 0,
                    Price = GetUnitWithFallback(row, dt),
                    TotalPrice = row["TOTALPRICE"] != DBNull.Value ? Convert.ToDecimal(row["TOTALPRICE"]) : 0,
                    Status = row["STATUS"] != DBNull.Value ? (string)row["STATUS"] : string.Empty
                });
            }
            return list;
        }

        public Ticket GetTicketById(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM TICKET WHERE TICKETID = :id", new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Ticket {
                    TicketID = Convert.ToInt32(row["TICKETID"]),
                    ShowtimeID = row["SHOWID"] != DBNull.Value ? Convert.ToInt32(row["SHOWID"]) : 0,
                    UserID = row["USERID"] != DBNull.Value ? Convert.ToInt32(row["USERID"]) : 0,
                    BookingDate = row["ISSUEDATE"] != DBNull.Value ? (DateTime)row["ISSUEDATE"] : DateTime.Now,
                    SeatNumber = row["SEATNUMBER"] != DBNull.Value ? Convert.ToInt32(row["SEATNUMBER"]) : 0,
                    Price = GetUnitWithFallback(row, dt),
                    TotalPrice = row["TOTALPRICE"] != DBNull.Value ? Convert.ToDecimal(row["TOTALPRICE"]) : 0,
                    Status = row["STATUS"] != DBNull.Value ? (string)row["STATUS"] : string.Empty
                };
            }
            return null;
        }

        public void InsertTicket(Ticket ticket)
        {
            DataTable schema = DatabaseHelper.ExecuteQuery("SELECT * FROM TICKET WHERE 1=0");
            List<string> columns = new List<string> { "TICKETID", "SHOWID", "STATUS", "ISSUEDATE" };
            List<string> values = new List<string> { "(SELECT NVL(MAX(TICKETID),0)+1 FROM TICKET)", ":showId", ":status", ":iDate" };
            List<OracleParameter> parameters = new List<OracleParameter> {
                new OracleParameter("showId", ticket.ShowtimeID),
                new OracleParameter("status", ticket.Status),
                new OracleParameter("iDate", ticket.BookingDate)
            };

            if (schema.Columns.Contains("USERID")) { columns.Add("USERID"); values.Add(":userId"); parameters.Add(new OracleParameter("userId", ticket.UserID)); }
            if (schema.Columns.Contains("SEATNUMBER")) { columns.Add("SEATNUMBER"); values.Add(":seat"); parameters.Add(new OracleParameter("seat", ticket.SeatNumber)); }
            if (schema.Columns.Contains("PRICE")) { columns.Add("PRICE"); values.Add(":uPrice"); parameters.Add(new OracleParameter("uPrice", ticket.Price)); }
            if (schema.Columns.Contains("TOTALPRICE")) { columns.Add("TOTALPRICE"); values.Add(":tPrice"); parameters.Add(new OracleParameter("tPrice", ticket.TotalPrice)); }

            string sql = "INSERT INTO TICKET (" + string.Join(", ", columns) + ") VALUES (" + string.Join(", ", values) + ")";
            DatabaseHelper.ExecuteNonQuery(sql, parameters.ToArray());
        }

        public void UpdateTicket(Ticket ticket)
        {
            DataTable schema = DatabaseHelper.ExecuteQuery("SELECT * FROM TICKET WHERE 1=0");
            List<string> sets = new List<string> { "SHOWID = :showId", "STATUS = :status", "ISSUEDATE = :iDate" };
            List<OracleParameter> parameters = new List<OracleParameter> {
                new OracleParameter("showId", ticket.ShowtimeID),
                new OracleParameter("status", ticket.Status),
                new OracleParameter("iDate", ticket.BookingDate)
            };

            if (schema.Columns.Contains("USERID")) { sets.Add("USERID = :userId"); parameters.Add(new OracleParameter("userId", ticket.UserID)); }
            if (schema.Columns.Contains("SEATNUMBER")) { sets.Add("SEATNUMBER = :seat"); parameters.Add(new OracleParameter("seat", ticket.SeatNumber)); }
            if (schema.Columns.Contains("PRICE")) { sets.Add("PRICE = :uPrice"); parameters.Add(new OracleParameter("uPrice", ticket.Price)); }
            if (schema.Columns.Contains("TOTALPRICE")) { sets.Add("TOTALPRICE = :tPrice"); parameters.Add(new OracleParameter("tPrice", ticket.TotalPrice)); }

            parameters.Add(new OracleParameter("id", ticket.TicketID));
            string sql = "UPDATE TICKET SET " + string.Join(", ", sets) + " WHERE TICKETID = :id";
            DatabaseHelper.ExecuteNonQuery(sql, parameters.ToArray());
        }

        public void DeleteTicket(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM TICKET WHERE TICKETID = :id", new OracleParameter("id", id));
        }

        private decimal GetUnitWithFallback(DataRow row, DataTable dt)
        {
            decimal unit = 0;
            // Try to find the PRICE column (case-insensitive)
            foreach (DataColumn col in dt.Columns)
            {
                if (col.ColumnName.ToUpper() == "PRICE")
                {
                    if (row[col.ColumnName] != DBNull.Value) unit = Convert.ToDecimal(row[col.ColumnName]);
                    break;
                }
            }

            // Fallback: If price is 0 but we have total and seats, calculate it
            if (unit == 0)
            {
                decimal total = 0;
                int seats = 0;
                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName.ToUpper() == "TOTALPRICE" && row[col.ColumnName] != DBNull.Value) total = Convert.ToDecimal(row[col.ColumnName]);
                    if (col.ColumnName.ToUpper() == "SEATNUMBER" && row[col.ColumnName] != DBNull.Value) seats = Convert.ToInt32(row[col.ColumnName]);
                }
                if (seats > 0) unit = total / seats;
            }
            return unit;
        }
    }
}

