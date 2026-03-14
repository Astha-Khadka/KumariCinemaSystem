using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public class PerformanceData
    {
        public string MovieTitle { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public string AvgLoad { get; set; }
    }

    public partial class Reports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindReportGrid();
            }
        }

        private void BindReportGrid()
        {
            try
            {
                // Detailed performance per movie
                string sql = @"
                    SELECT m.TITLE, 
                           CAST(SUM(NVL(t.SEATNUMBER,0)) AS NUMBER(10)) as SOLDCOUNT, 
                           CAST(SUM(NVL(t.TOTALPRICE,0)) AS NUMBER(12,2)) as TOTALREVENUE,
                           CAST(ROUND(AVG(h.CAPACITY), 0) AS NUMBER(10)) as AVGCAPACITY
                    FROM MOVIE m
                    JOIN SHOWTABLE s ON m.MOVIEID = s.MOVIEID
                    LEFT JOIN TICKET t ON s.SHOWID = t.SHOWID AND t.STATUS != 'Cancelled'
                    JOIN HALL h ON s.HALLID = h.HALLID
                    GROUP BY m.TITLE";

                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                var list = new List<PerformanceData>();
                int totalSold = 0;
                decimal totalRev = 0;

                foreach (DataRow row in dt.Rows)
                {
                    int sold = row["SOLDCOUNT"] != DBNull.Value ? Convert.ToInt32(row["SOLDCOUNT"]) : 0;
                    decimal revenue = row["TOTALREVENUE"] != DBNull.Value ? Convert.ToDecimal(row["TOTALREVENUE"]) : 0;
                    int cap = row["AVGCAPACITY"] != DBNull.Value ? Convert.ToInt32(row["AVGCAPACITY"]) : 1;
                    double load = cap > 0 ? (double)sold / cap * 100 : 0;

                    totalSold += sold;
                    totalRev += revenue;

                    list.Add(new PerformanceData
                    {
                        MovieTitle = row["TITLE"].ToString(),
                        TicketsSold = sold,
                        Revenue = revenue,
                        AvgLoad = string.Format("{0:F1}%", load)
                    });
                }

                if (list.Count == 0)
                {
                    list.Add(new PerformanceData { MovieTitle = "No Data Yet - Add movies and sell tickets!", TicketsSold = 0, Revenue = 0, AvgLoad = "0%" });
                }

                gvReport.DataSource = list;
                gvReport.DataBind();

                // Update summary stat Literals
                lblTotalAdmissions.Text = totalSold.ToString("N0");
                lblTotalRevenue.Text = "Rs. " + totalRev.ToString("N2");

                // Active shows count
                DataTable showsDt = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) as CNT FROM SHOWTABLE");
                lblActiveShows.Text = showsDt.Rows[0]["CNT"].ToString();

                // Cancellation rate
                DataTable cancelledDt = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) as CNT FROM TICKET WHERE STATUS = 'Cancelled'");
                int cCount = Convert.ToInt32(cancelledDt.Rows[0]["CNT"]);
                double cRate = (totalSold + cCount) > 0 ? (double)cCount / (totalSold + cCount) * 100 : 0;
                lblCancellationRate.Text = string.Format("{0:F1}%", cRate);
            }
            catch (Exception)
            {
                // Safe fallback if DB not available
                lblTotalAdmissions.Text = "0";
                lblTotalRevenue.Text = "Rs. 0.00";
                lblActiveShows.Text = "0";
                lblCancellationRate.Text = "0%";

                var fallback = new List<PerformanceData>
                {
                    new PerformanceData { MovieTitle = "Unable to fetch report data. Please contact support.", TicketsSold = 0, Revenue = 0, AvgLoad = "0%" }
                };
                gvReport.DataSource = fallback;
                gvReport.DataBind();
            }
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('PDF Export is being prepared for the next version.');</script>");
        }
    }
}
