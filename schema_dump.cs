using System;
using System.Data;
using KumariCinemaSystem.DAL;
using Oracle.ManagedDataAccess.Client;

namespace TestApp {
    class Program {
        static void Main() {
            try {
                // Table schema dump
                string sqlSchema = "SELECT table_name, column_name FROM user_tab_columns WHERE table_name IN ('TICKET', 'SHOWTABLE', 'MOVIE') ORDER BY table_name, column_id";
                DataTable dtSchema = DatabaseHelper.ExecuteQuery(sqlSchema);
                Console.WriteLine("Dumping Schema Information:");
                foreach (DataRow row in dtSchema.Rows) {
                    Console.WriteLine($"{row["TABLE_NAME"]}.{row["COLUMN_NAME"]}");
                }

                // Testing the exact query that failed
                string hallId = "1"; // Just test with dummy ID
                string sqlTest = @"
                    SELECT m.TITLE AS ""MovieTitle"", 
                           t.TOTALPRICE AS ""TP""
                    FROM SHOWTABLE s
                    JOIN MOVIE m ON s.MOVIEID = m.MOVIEID
                    LEFT JOIN TICKET t ON t.SHOWID = s.SHOWID
                    WHERE s.HALLID = :hid
                    FETCH FIRST 1 ROWS ONLY";
                
                try {
                    DatabaseHelper.ExecuteQuery(sqlTest, new OracleParameter("hid", "1"));
                    Console.WriteLine("\nQuery with T.TOTALPRICE worked.");
                } catch (Exception ex) {
                    Console.WriteLine("\nQuery with T.TOTALPRICE failed: " + ex.Message);
                }

            } catch (Exception ex) {
                Console.WriteLine("Overall Error: " + ex.Message);
            }
        }
    }
}
