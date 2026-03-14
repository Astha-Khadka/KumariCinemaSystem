using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class TheatreRepository
    {
        public List<Theatre> GetAllTheatres()
        {
            List<Theatre> theatres = new List<Theatre>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM THEATRE");
            foreach (DataRow row in dt.Rows)
            {
                theatres.Add(new Theatre {
                    TheatreID = Convert.ToInt32(row["THEATREID"]),
                    Name = row["NAME"] != DBNull.Value ? (string)row["NAME"] : string.Empty,
                    Location = row["LOCATION"] != DBNull.Value ? (string)row["LOCATION"] : string.Empty,
                    ContactNumber = row["CONTACTDETAILS"] != DBNull.Value ? (string)row["CONTACTDETAILS"] : string.Empty
                });
            }
            return theatres;
        }

        public Theatre GetTheatreById(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM THEATRE WHERE THEATREID = :id", new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Theatre {
                    TheatreID = Convert.ToInt32(row["THEATREID"]),
                    Name = (string)row["NAME"],
                    Location = row["LOCATION"] != DBNull.Value ? (string)row["LOCATION"] : string.Empty,
                    ContactNumber = row["CONTACTDETAILS"] != DBNull.Value ? (string)row["CONTACTDETAILS"] : string.Empty
                };
            }
            return null;
        }

        public void InsertTheatre(Theatre theatre)
        {
            string sql = "INSERT INTO THEATRE (THEATREID, NAME, LOCATION, CONTACTDETAILS) " +
                         "VALUES ((SELECT NVL(MAX(THEATREID),0)+1 FROM THEATRE), :name, :location, :contact)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("name", theatre.Name),
                new OracleParameter("location", theatre.Location),
                new OracleParameter("contact", theatre.ContactNumber));
        }

        public void UpdateTheatre(Theatre theatre)
        {
            string sql = "UPDATE THEATRE SET NAME = :name, LOCATION = :location, CONTACTDETAILS = :contact WHERE THEATREID = :id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("name", theatre.Name),
                new OracleParameter("location", theatre.Location),
                new OracleParameter("contact", theatre.ContactNumber),
                new OracleParameter("id", theatre.TheatreID));
        }

        public void DeleteTheatre(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM THEATRE WHERE THEATREID = :id", new OracleParameter("id", id));
        }
    }
}

