using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.DAL;
using KumariCinemaSystem.Models;
using Oracle.ManagedDataAccess.Client;

namespace KumariCinemaSystem
{
    public partial class TheaterMovieReport : System.Web.UI.Page
    {
        private TheatreRepository _theatreRepo = new TheatreRepository();
        private HallRepository _hallRepo = new HallRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheatres();
                pnlResult.Visible = false;
                pnlHallSummary.Visible = false;
            }
        }

        private void LoadTheatres()
        {
            ddlTheatre.Items.Clear();
            ddlTheatre.Items.Add(new ListItem("-- Select Theatre --", "0"));
            foreach (var t in _theatreRepo.GetAllTheatres())
                ddlTheatre.Items.Add(new ListItem(t.Name + " (" + t.Location + ")", t.TheatreID.ToString()));
            
            LoadHalls(0);
        }

        private void LoadHalls(int theatreId)
        {
            ddlHall.Items.Clear();
            ddlHall.Items.Add(new ListItem("-- Select Hall --", "0"));
            foreach (var h in _hallRepo.GetAllHalls())
            {
                if (theatreId == 0 || h.TheatreID == theatreId)
                    ddlHall.Items.Add(new ListItem("Hall " + h.HallNumber, h.HallID.ToString()));
            }
        }

        protected void ddlTheatre_Changed(object sender, EventArgs e)
        {
            int theatreId = int.Parse(ddlTheatre.SelectedValue);
            LoadHalls(theatreId);
            pnlResult.Visible = false;
            pnlHallSummary.Visible = false;
            divEmpty.Visible = true;
        }

        protected void ddlHall_Changed(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            int hallId = int.Parse(ddlHall.SelectedValue);
            if (hallId == 0)
            {
                pnlResult.Visible = false;
                pnlHallSummary.Visible = false;
                divEmpty.Visible = true;
                return;
            }

            // Hall details
            var hall = _hallRepo.GetHallById(hallId);
            if (hall == null) return;

            litHallName.Text = "Hall " + hall.HallNumber;
            litCapacity.Text = hall.Capacity.ToString("N0");
            
            // Theatre name
            var theatre = _theatreRepo.GetTheatreById(hall.TheatreID);
            litTheaterName.Text = theatre != null ? theatre.Name + ", " + theatre.Location : "N/A";

            // DEBUG COMMENT: Manual Refresh Check - If error is at line 105 below, source is updated.
            bool isSourceRefreshed = true; 

            // Movies & showtimes query
            string sql = @"
                SELECT CAST(m.TITLE AS VARCHAR2(200))     AS MovieTitle,
                       CAST(m.MOVIETYPE AS VARCHAR2(100)) AS Genre,
                       CAST(m.DURATION AS NUMBER(10))     AS Duration,
                       s.SHOWDATE                         AS ShowDate,
                       s.SHOWTIME                         AS ShowTime,
                       CAST(NVL(SUM(t.TOTALPRICE) / NULLIF(SUM(t.SEATNUMBER), 0), 0) AS NUMBER(10,2)) AS Price,
                       CAST(SUM(t.SEATNUMBER) AS NUMBER(10)) AS TicketsSold
                FROM SHOWTABLE s
                JOIN MOVIE m   ON s.MOVIEID = m.MOVIEID
                LEFT JOIN TICKET t ON t.SHOWID = s.SHOWID AND t.STATUS != 'Cancelled'
                WHERE s.HALLID = :hid
                GROUP BY m.TITLE, m.MOVIETYPE, m.DURATION, s.SHOWDATE, s.SHOWTIME
                ORDER BY s.SHOWDATE DESC, s.SHOWTIME DESC";

            // Execute query (Previously line 99, now should be line 105 or similar)
            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new OracleParameter("hid", hallId));

            litShowCount.Text = dt.Rows.Count.ToString();

            gvSchedule.DataSource = dt;
            gvSchedule.DataBind();

            pnlResult.Visible = true;
            pnlHallSummary.Visible = true;
            divEmpty.Visible = false;
        }
    }
}
