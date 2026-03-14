using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.DAL;
using KumariCinemaSystem.Models;

namespace KumariCinemaSystem
{
    public partial class UserTicket : System.Web.UI.Page
    {
        private UserRepository _userRepo = new UserRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
                pnlResult.Visible = false;
                pnlUserSummary.Visible = false;
            }
        }

        private void LoadUsers()
        {
            ddlUser.Items.Clear();
            ddlUser.Items.Add(new ListItem("-- Select a User --", "0"));
            foreach (var u in _userRepo.GetAllUsers())
                ddlUser.Items.Add(new ListItem(u.UserName + " (" + u.Email + ")", u.UserId.ToString()));
        }

        protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            GenerateReport();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlUser.SelectedIndex = 0;
            pnlResult.Visible = false;
            pnlUserSummary.Visible = false;
            divEmpty.Visible = true;
            divPlaceholder.Visible = true;
        }

        private void GenerateReport()
        {
            int userId = int.Parse(ddlUser.SelectedValue);
            if (userId == 0)
            {
                pnlResult.Visible = false;
                pnlUserSummary.Visible = false;
                divEmpty.Visible = true;
                divPlaceholder.Visible = true;
                return;
            }

            // Load user profile
            var user = _userRepo.GetUserById(userId);
            if (user == null) return;

            litUserName.Text = user.UserName;
            litEmail.Text = string.IsNullOrEmpty(user.Email) ? "N/A" : user.Email;
            pnlUserSummary.Visible = true;
            divPlaceholder.Visible = false;

            // SQL: tickets for this user with movie/hall details
            string sql = @"
                SELECT t.TICKETID,
                       m.TITLE        AS MovieTitle,
                       s.SHOWDATE     AS ShowDate,
                       s.SHOWTIME     AS ShowTime,
                       h.HALLNUMBER   AS HallName,
                       t.SEATNUMBER   AS SeatNumber,
                       t.TOTALPRICE   AS TotalPrice,
                       t.ISSUEDATE    AS IssueDate,
                       t.STATUS       AS Status
                FROM TICKET t
                JOIN SHOWTABLE s  ON t.SHOWID  = s.SHOWID
                JOIN MOVIE m      ON s.MOVIEID = m.MOVIEID
                JOIN HALL h       ON s.HALLID  = h.HALLID
                WHERE t.USERID = :p_userId
                ORDER BY t.ISSUEDATE DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                new Oracle.ManagedDataAccess.Client.OracleParameter("p_userId", userId));

            // Compute summary stats
            int total = dt.Rows.Count;
            decimal spent = 0;
            int confirmed = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["TotalPrice"] != DBNull.Value) spent += Convert.ToDecimal(row["TotalPrice"]);
                if (row["Status"].ToString() == "Confirmed") confirmed++;
            }

            litTotalTickets.Text = total.ToString();
            litSpent.Text = spent.ToString("N2");
            litConfirmed.Text = confirmed.ToString();

            gvUserTickets.DataSource = dt;
            gvUserTickets.DataBind();

            pnlResult.Visible = true;
            divEmpty.Visible = false;
        }
    }
}
