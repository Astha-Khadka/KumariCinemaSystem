using System;
using System.Data;
using KumariCinemaSystem.DAL;

namespace TestApp {
    class Program {
        static void Main(string[] args) {
            try {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT column_name FROM user_tab_columns WHERE table_name = 'TICKET'");
                foreach (DataRow row in dt.Rows) {
                    Console.WriteLine(row["COLUMN_NAME"]);
                }
            } catch (Exception ex) {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
