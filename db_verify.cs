using System;
using System.Data;
using KumariCinemaSystem.DAL;

namespace TestApp {
    class Program {
        static void Main(string[] args) {
            try {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT table_name, column_name FROM user_tab_columns WHERE table_name IN ('TICKET', 'SHOWTABLE', 'TICKETPRICE') ORDER BY table_name, column_id");
                foreach (DataRow row in dt.Rows) {
                    Console.WriteLine(row["TABLE_NAME"] + "." + row["COLUMN_NAME"]);
                }
            } catch (Exception ex) {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
