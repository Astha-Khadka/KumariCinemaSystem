using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

class Program {
    static void Main() {
        try {
            string connString = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1522))(CONNECT_DATA=(SERVICE_NAME=orclpdb)));User Id=KumariCinemas;Password=1234;";
            using (OracleConnection conn = new OracleConnection(connString)) {
                conn.Open();
                string sql = @"
                    SELECT m.TITLE, 
                           COUNT(t.TICKETID) as SoldCount, 
                           SUM(NVL(s.PRICE,0)) as TotalRevenue,
                           AVG(h.CAPACITY) as AvgCapacity
                    FROM MOVIE m
                    JOIN SHOWTABLE s ON m.MOVIEID = s.MOVIEID
                    LEFT JOIN TICKET t ON s.SHOWID = t.SHOWID
                    JOIN HALL h ON s.HALLID = h.HALLID
                    GROUP BY m.TITLE";
                using (OracleCommand cmd = new OracleCommand(sql, conn)) {
                    using (OracleDataAdapter adapter = new OracleDataAdapter(cmd)) {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        foreach (DataRow row in dt.Rows) {
                            int sold = Convert.ToInt32(row["SoldCount"]);
                            decimal revenue = row["TotalRevenue"] != DBNull.Value ? Convert.ToDecimal(row["TotalRevenue"]) : 0;
                            // Wait, wait... `row["SoldCount"]`? No! The column name returned by Oracle driver!
                            // Oracle converts column aliases to UPPERCASE if they are not quoted!
                            // "SoldCount" will be "SOLDCOUNT"
                            Console.WriteLine(row["TITLE"] + " | " + row["SOLDCOUNT"]);
                        }
                    }
                }
            }
        } catch (Exception ex) {
            Console.WriteLine("ERROR: " + ex.Message);
            Console.WriteLine(ex.StackTrace);
        }
    }
}
