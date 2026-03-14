using System;
using System.Data;
using KumariCinemaSystem.DAL;

namespace TestApp {
    class Program {
        static void Main(string[] args) {
            try {
                Console.WriteLine("--- TicketPrice Table Data ---");
                DataTable tp = DatabaseHelper.ExecuteQuery("SELECT * FROM TicketPrice");
                foreach (DataRow row in tp.Rows) {
                    Console.WriteLine($"ID: {row["PRICEID"]}, Type: {row["PRICETYPE"]}, Amount: {row["AMOUNT"]}, TheatreID: {row["THEATREID"]}");
                }
                if (tp.Rows.Count == 0) Console.WriteLine("TicketPrice table is EMPTY.");

                Console.WriteLine("\n--- Theatre Table Data ---");
                DataTable th = DatabaseHelper.ExecuteQuery("SELECT THEATREID, NAME FROM THEATRE");
                foreach (DataRow row in th.Rows) {
                    Console.WriteLine($"ID: {row["THEATREID"]}, Name: {row["NAME"]}");
                }

                Console.WriteLine("\n--- Hall Table Data ---");
                DataTable hl = DatabaseHelper.ExecuteQuery("SELECT HALLID, HALLNUMBER, THEATREID FROM HALL");
                foreach (DataRow row in hl.Rows) {
                    Console.WriteLine($"ID: {row["HALLID"]}, Num: {row["HALLNUMBER"]}, TheatreID: {row["THEATREID"]}");
                }

                Console.WriteLine("\n--- ShowTable Data (Sample) ---");
                DataTable sh = DatabaseHelper.ExecuteQuery("SELECT SHOWID, HALLID FROM SHOWTABLE FETCH FIRST 5 ROWS ONLY");
                foreach (DataRow row in sh.Rows) {
                    Console.WriteLine($"ShowID: {row["SHOWID"]}, HallID: {row["HALLID"]}");
                }

            } catch (Exception ex) {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
