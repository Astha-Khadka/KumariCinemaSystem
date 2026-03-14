using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class TicketPriceRepository
    {
        public List<TicketPrice> GetAllPrices()
        {
            List<TicketPrice> list = new List<TicketPrice>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM TicketPrice");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TicketPrice {
                    PriceID = Convert.ToInt32(row["PRICEID"]),
                    Amount = Convert.ToDecimal(row["AMOUNT"]),
                    PriceType = row["PRICETYPE"] != DBNull.Value ? row["PRICETYPE"].ToString() : "",
                    TheatreID = row["THEATREID"] != DBNull.Value ? Convert.ToInt32(row["THEATREID"]) : 0
                });
            }
            return list;
        }

        public List<TicketPrice> GetPricesByTheatre(int theatreId)
        {
            List<TicketPrice> list = new List<TicketPrice>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM TicketPrice WHERE THEATREID = :id", new OracleParameter("id", theatreId));
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TicketPrice {
                    PriceID = Convert.ToInt32(row["PRICEID"]),
                    Amount = Convert.ToDecimal(row["AMOUNT"]),
                    PriceType = row["PRICETYPE"] != DBNull.Value ? row["PRICETYPE"].ToString() : "",
                    TheatreID = Convert.ToInt32(row["THEATREID"])
                });
            }
            return list;
        }
    }
}
