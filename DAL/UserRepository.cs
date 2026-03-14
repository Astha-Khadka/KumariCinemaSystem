using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem.DAL
{
    public class UserRepository
    {
        public List<Models.User> GetAllUsers()
        {
            List<Models.User> users = new List<Models.User>();
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Users");
            foreach (DataRow row in dt.Rows)
            {
                users.Add(new Models.User {
                    UserId = Convert.ToInt32(row["USERID"]),
                    UserName = (string)row["USERNAME"],
                    Email = row["EMAIL"] != DBNull.Value ? (string)row["EMAIL"] : string.Empty,
                    Phone = row["PHONE"] != DBNull.Value ? (string)row["PHONE"] : string.Empty,
                    CreatedAt = row["CREATEDAT"] != DBNull.Value ? (DateTime)row["CREATEDAT"] : DateTime.Now
                });
            }
            return users;
        }

        public Models.User GetUserById(int id)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Users WHERE USERID = :id", new OracleParameter("id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Models.User {
                    UserId = Convert.ToInt32(row["USERID"]),
                    UserName = (string)row["USERNAME"],
                    Email = row["EMAIL"] != DBNull.Value ? (string)row["EMAIL"] : string.Empty,
                    Phone = row["PHONE"] != DBNull.Value ? (string)row["PHONE"] : string.Empty,
                    CreatedAt = row["CREATEDAT"] != DBNull.Value ? (DateTime)row["CREATEDAT"] : DateTime.Now
                };
            }
            return null;
        }

        public void InsertUser(Models.User user)
        {
            string sql = "INSERT INTO Users (USERID, USERNAME, EMAIL, PHONE, CREATEDAT) " +
                         "VALUES ((SELECT NVL(MAX(USERID),0)+1 FROM Users), :name, :email, :phone, :now)";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("name", user.UserName),
                new OracleParameter("email", user.Email),
                new OracleParameter("phone", user.Phone),
                new OracleParameter("now", DateTime.Now));
        }

        public void UpdateUser(Models.User user)
        {
            string sql = "UPDATE Users SET USERNAME = :name, EMAIL = :email, PHONE = :phone WHERE USERID = :id";
            DatabaseHelper.ExecuteNonQuery(sql,
                new OracleParameter("name", user.UserName),
                new OracleParameter("email", user.Email),
                new OracleParameter("phone", user.Phone),
                new OracleParameter("id", user.UserId));
        }

        public void DeleteUser(int id)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Users WHERE USERID = :id", new OracleParameter("id", id));
        }
    }
}

