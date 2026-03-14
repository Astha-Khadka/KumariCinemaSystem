using System;
using System.Data;
using KumariCinemaSystem.DAL;
using Oracle.ManagedDataAccess.Client;

namespace SchemaCheck {
    class Program {
        static void Main() {
            try {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM TICKET WHERE 1=0");
                Console.WriteLine("Columns in TICKET table:");
                foreach (DataColumn col in dt.Columns) {
                    Console.WriteLine("- " + col.ColumnName);
                }
            } catch (Exception ex) {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
