using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using KumariCinemaSystem.DAL;
using KumariCinemaSystem.Models;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemaSystem
{
    // DTO for occupancy data
    public class HallOccupancy
    {
        public int Rank { get; set; }
        public string HallNumber { get; set; }
        public string TheatreName { get; set; }
        public string Location { get; set; }
        public int Capacity { get; set; }
        public int PaidTickets { get; set; }
        public double OccupancyPct { get; set; }
        public decimal Revenue { get; set; }
    }

    public partial class OccupancyReport : System.Web.UI.Page
    {
        private MovieRepository _movieRepo = new MovieRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
                pnlResult.Visible = false;
            }
        }

        private void LoadMovies()
        {
            ddlMovie.Items.Clear();
            ddlMovie.Items.Add(new ListItem("-- Select a Movie --", "0"));
            foreach (var m in _movieRepo.GetAllMovies())
                ddlMovie.Items.Add(new ListItem(m.Title + " (" + m.MovieType + ")", m.MovieID.ToString()));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int movieId = int.Parse(ddlMovie.SelectedValue);
            if (movieId == 0) return;

            // Movie details
            var movie = _movieRepo.GetMovieById(movieId);
            if (movie == null) return;

            litMovieTitle.Text = movie.Title;
            litGenre.Text = movie.MovieType;
            litDuration.Text = movie.Duration.ToString();

            // Occupancy query: only Confirmed (paid) tickets counted
            string sql = @"
                SELECT CAST(h.HALLNUMBER AS VARCHAR2(50)) as HALLNUMBER,
                       CAST(th.NAME AS VARCHAR2(100))     AS THEATRENAME,
                       CAST(th.LOCATION AS VARCHAR2(100)) AS LOCATION,
                       CAST(h.CAPACITY AS NUMBER(10))     AS CAPACITY,
                       CAST(SUM(NVL(t.SEATNUMBER, 0)) AS NUMBER(10)) AS PAIDTICKETS,
                       CAST(ROUND(SUM(NVL(t.SEATNUMBER, 0)) * 100.0 / NULLIF(GREATEST(COUNT(DISTINCT s.SHOWID), 1) * h.CAPACITY, 0), 2) AS NUMBER(10,2)) AS OCCUPANCYPCT,
                       CAST(SUM(NVL(t.TOTALPRICE, 0)) AS NUMBER(12,2)) AS REVENUE
                FROM HALL h
                JOIN THEATRE th ON h.THEATREID = th.THEATREID
                LEFT JOIN SHOWTABLE s ON h.HALLID = s.HALLID AND s.MOVIEID = :mid
                LEFT JOIN TICKET t ON t.SHOWID = s.SHOWID AND t.STATUS = 'Confirmed'
                GROUP BY h.HALLNUMBER, th.NAME, th.LOCATION, h.CAPACITY
                ORDER BY 6 DESC NULLS LAST, 5 DESC NULLS LAST, h.HALLNUMBER ASC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new OracleParameter("mid", movieId));

            // Build typed list with rank
            var list = new List<HallOccupancy>();
            int rank = 1;
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new HallOccupancy
                {
                    Rank = rank++,
                    HallNumber = row["HALLNUMBER"].ToString(),
                    TheatreName = row["THEATRENAME"].ToString(),
                    Location = row["LOCATION"].ToString(),
                    Capacity = Convert.ToInt32(row["CAPACITY"]),
                    PaidTickets = Convert.ToInt32(row["PAIDTICKETS"]),
                    OccupancyPct = row["OCCUPANCYPCT"] != DBNull.Value ? Convert.ToDouble(row["OCCUPANCYPCT"]) : 0,
                    Revenue = row["REVENUE"] != DBNull.Value ? Convert.ToDecimal(row["REVENUE"]) : 0
                });
            }

            // Top 3 for podium cards
            var top3 = list.Count >= 3 ? list.GetRange(0, 3) : list;
            rptTop3.DataSource = top3;
            rptTop3.DataBind();

            // Full table
            gvOccupancy.DataSource = list;
            gvOccupancy.DataBind();

            pnlResult.Visible = true;
        }
    }
}

