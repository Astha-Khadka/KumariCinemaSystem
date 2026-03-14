using System;
using System.Data;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class Dashboard : System.Web.UI.Page
    {
        private UserRepository _userRepository;
        private MovieRepository _movieRepository;

        protected void Page_Load(object sender, EventArgs e)
        {
            _userRepository = new UserRepository();
            _movieRepository = new MovieRepository();

            if (!IsPostBack)
            {
                LoadDashboardMetrics();
            }
        }

        private void LoadDashboardMetrics()
        {
            // Real counts from DB
            int totalUsers = _userRepository.GetAllUsers().Count;
            int totalMovies = _movieRepository.GetAllMovies().Count;

            int totalTickets = 0;
            int totalTheaters = 0;

            try
            {
                DataTable ticketDt = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) as CNT FROM TICKET");
                totalTickets = Convert.ToInt32(ticketDt.Rows[0]["CNT"]);
            }
            catch { totalTickets = 0; }

            try
            {
                DataTable theatreDt = DatabaseHelper.ExecuteQuery("SELECT COUNT(*) as CNT FROM THEATRE");
                totalTheaters = Convert.ToInt32(theatreDt.Rows[0]["CNT"]);
            }
            catch { totalTheaters = 0; }

            // Bind values to ASP label controls
            lblTotalUsers.InnerText = totalUsers.ToString("N0");
            lblTotalMovies.InnerText = totalMovies.ToString("N0");
            lblTotalTickets.InnerText = totalTickets.ToString("N0");
            lblTotalTheaters.InnerText = totalTheaters.ToString("N0");

            LoadRecentMovies();
            LoadRecentTickets();
            LoadChartData();
        }

        private void LoadRecentMovies()
        {
            try
            {
                string sql = "SELECT * FROM (SELECT MOVIEID, TITLE, MOVIETYPE, DURATION, LANGUAGE FROM MOVIE ORDER BY MOVIEID DESC) WHERE ROWNUM <= 5";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                gvRecentMovies.DataSource = dt;
                gvRecentMovies.DataBind();
            }
            catch { }
        }

        private void LoadRecentTickets()
        {
            try
            {
                string sql = @"
                    SELECT * FROM (
                        SELECT t.TICKETID, u.USERNAME, m.TITLE as MOVIE, s.SHOWDATE, t.TOTALPRICE, t.STATUS 
                        FROM TICKET t
                        JOIN Users u ON t.USERID = u.USERID
                        JOIN SHOWTABLE s ON t.SHOWID = s.SHOWID
                        JOIN MOVIE m ON s.MOVIEID = m.MOVIEID
                        ORDER BY t.TICKETID DESC
                    ) WHERE ROWNUM <= 5";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                gvRecentTickets.DataSource = dt;
                gvRecentTickets.DataBind();
            }
            catch { }
        }

        public string ChartLabels { get; set; } = "[]";
        public string ChartData { get; set; } = "[]";

        private void LoadChartData()
        {
            try
            {
                // Let's get total ticket sales per movie
                string sql = @"
                    SELECT m.TITLE, COUNT(t.TICKETID) as TICKETS_SOLD
                    FROM MOVIE m
                    JOIN SHOWTABLE s ON m.MOVIEID = s.MOVIEID
                    LEFT JOIN TICKET t ON s.SHOWID = t.SHOWID AND t.STATUS = 'Confirmed'
                    GROUP BY m.TITLE
                    ORDER BY TICKETS_SOLD DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);

                System.Collections.Generic.List<string> labels = new System.Collections.Generic.List<string>();
                System.Collections.Generic.List<int> data = new System.Collections.Generic.List<int>();

                foreach (DataRow row in dt.Rows)
                {
                    labels.Add("'" + row["TITLE"].ToString().Replace("'", "\\'") + "'");
                    data.Add(Convert.ToInt32(row["TICKETS_SOLD"]));
                }

                ChartLabels = "[" + string.Join(",", labels) + "]";
                ChartData = "[" + string.Join(",", data) + "]";
            }
            catch { }
        }
    }
}

