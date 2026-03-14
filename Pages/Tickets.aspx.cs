using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class Tickets : System.Web.UI.Page
    {
        private TicketRepository _repo = new TicketRepository();
        private UserRepository _userRepo = new UserRepository();
        private ShowtimeRepository _showRepo = new ShowtimeRepository();
        private TicketPriceRepository _priceRepo = new TicketPriceRepository();
        private TheatreRepository _theatreRepo = new TheatreRepository();
        private HallRepository _hallRepo = new HallRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadLookups();
                BindGrid();
            }
        }

        private void LoadLookups()
        {
            var users = _userRepo.GetAllUsers();
            ddlUser.Items.Clear();
            ddlUser.Items.Add(new ListItem("-- Select User --", "0"));
            foreach (var u in users) ddlUser.Items.Add(new ListItem(u.UserName, u.UserId.ToString()));

            // Load showtimes with movie name, date and hall for nicer dropdown
            ddlShowtime.Items.Clear();
            ddlShowtime.Items.Add(new ListItem("-- Select Showtime --", "0"));
            try
            {
                System.Data.DataTable dt = KumariCinemaSystem.DAL.DatabaseHelper.ExecuteQuery(
                    "SELECT s.SHOWID, m.TITLE, s.SHOWDATE, s.SHOWTIME, h.HALLNUMBER " +
                    "FROM SHOWTABLE s " +
                    "JOIN MOVIE m ON s.MOVIEID = m.MOVIEID " +
                    "JOIN HALL h  ON s.HALLID  = h.HALLID " +
                    "ORDER BY s.SHOWDATE DESC, s.SHOWTIME");
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    string label = string.Format("{0} | {1:dd-MMM-yyyy} {2} | Hall {3}",
                        row["TITLE"],
                        row["SHOWDATE"] != System.DBNull.Value ? (DateTime)row["SHOWDATE"] : DateTime.Now,
                        row["SHOWTIME"] != System.DBNull.Value ? ((DateTime)row["SHOWTIME"]).ToString("hh:mm tt") : "",
                        row["HALLNUMBER"]);
                    ddlShowtime.Items.Add(new ListItem(label, row["SHOWID"].ToString()));
                }
            }
            catch
            {
                // fallback: plain list from repository
                foreach (var s in _showRepo.GetAllShowtimes())
                    ddlShowtime.Items.Add(new ListItem("Show #" + s.ShowtimeID, s.ShowtimeID.ToString()));
            }

            // Pre-load initial prices (defaults)
            LoadPricesForShowtime();
        }

        protected void ddlShowtime_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadPricesForShowtime();
        }

        private void LoadPricesForShowtime()
        {
            int showId = int.Parse(ddlShowtime.SelectedValue);
            ddlPriceType.Items.Clear();
            ddlPriceType.Items.Add(new ListItem("-- Select Price Type --", "0"));
            litPriceDisplay.Text = "";

            if (showId > 0)
            {
                var show = _showRepo.GetShowtimeById(showId);
                if (show != null)
                {
                    var hall = _hallRepo.GetHallById(show.HallID);
                    if (hall != null)
                    {
                        var prices = _priceRepo.GetPricesByTheatre(hall.TheatreID);
                        foreach (var p in prices)
                        {
                            string priceLabel = string.Format("{0} - {1:0.00}", p.PriceType, p.Amount);
                            ddlPriceType.Items.Add(new ListItem(priceLabel, p.Amount.ToString()));
                        }
                    }
                }
            }

            // Fallback: If no prices were loaded from DB, add defaults so the app is usable
            if (ddlPriceType.Items.Count <= 1)
            {
                ddlPriceType.Items.Add(new ListItem("Normal - 500.00", "500"));
                ddlPriceType.Items.Add(new ListItem("VIP - 1000.00", "1000"));
                ddlPriceType.Items.Add(new ListItem("Student - 350.00", "350"));
            }
        }

        protected void ddlPriceType_Changed(object sender, EventArgs e)
        {
            if (ddlPriceType.SelectedIndex > 0)
            {
                litPriceDisplay.Text = "Unit Price: " + ddlPriceType.SelectedValue;
            }
            else
            {
                litPriceDisplay.Text = "";
            }
        }

        private void BindGrid() { gvTickets.DataSource = _repo.GetAllTickets(); gvTickets.DataBind(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int userId = int.Parse(ddlUser.SelectedValue);
            int showId = int.Parse(ddlShowtime.SelectedValue);
            int seatsValue = int.Parse(txtSeats.Text == "" ? "1" : txtSeats.Text);
            decimal unitPrice = decimal.Parse(ddlPriceType.SelectedValue == "" ? "0" : ddlPriceType.SelectedValue);
            decimal total = unitPrice * seatsValue;

            _repo.InsertTicket(new Ticket { 
                UserID = userId, 
                ShowtimeID = showId,
                SeatNumber = seatsValue,
                Price = unitPrice,
                TotalPrice = total,
                BookingDate = DateTime.Now,
                Status = ddlStatus.SelectedValue
            });
            ShowMessage("Ticket issued."); ClearFields(); BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtTicketID.Text, out id)) {
                int userId = int.Parse(ddlUser.SelectedValue);
                int showId = int.Parse(ddlShowtime.SelectedValue);
                int seatsValue = int.Parse(txtSeats.Text == "" ? "1" : txtSeats.Text);
                decimal unitPrice = decimal.Parse(ddlPriceType.SelectedValue == "" ? "0" : ddlPriceType.SelectedValue);
                decimal total = unitPrice * seatsValue;

                _repo.UpdateTicket(new Ticket { 
                    TicketID = id,
                    UserID = userId, 
                    ShowtimeID = showId,
                    SeatNumber = seatsValue, 
                    Price = unitPrice,
                    TotalPrice = total,
                    BookingDate = DateTime.Now, // Or keep original date if we had it
                    Status = ddlStatus.SelectedValue
                });
                ShowMessage("Ticket record updated."); ClearFields(); BindGrid();
            } else ShowError("Select a ticket to update.");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtTicketID.Text, out id)) {
                _repo.DeleteTicket(id); ShowMessage("Ticket record deleted."); ClearFields(); BindGrid();
            } else ShowError("Select a ticket to delete.");
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        protected void gvTickets_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvTickets.SelectedDataKey.Value;
            var t = _repo.GetTicketById(id);
            if (t != null) {
                txtTicketID.Text = t.TicketID.ToString();
                ddlUser.SelectedValue = t.UserID.ToString();
                ddlShowtime.SelectedValue = t.ShowtimeID.ToString();
                LoadPricesForShowtime();
                txtSeats.Text = t.SeatNumber.ToString();
                if (ddlPriceType.Items.FindByValue(t.Price.ToString("0.00")) != null)
                {
                    ddlPriceType.SelectedValue = t.Price.ToString("0.00");
                }
                else if (ddlPriceType.Items.FindByValue(t.Price.ToString("0")) != null)
                {
                    ddlPriceType.SelectedValue = t.Price.ToString("0");
                }
                ddlStatus.SelectedValue = t.Status;
            }
        }

        private void ClearFields() { txtTicketID.Text = ""; ddlUser.SelectedIndex = 0; ddlShowtime.SelectedIndex = 0; txtSeats.Text = ""; LoadPricesForShowtime(); ddlStatus.SelectedIndex = 0; lblMessage.Visible = false; litPriceDisplay.Text = ""; }
        private void ShowMessage(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-success d-block mb-3"; lblMessage.Visible = true; }
        private void ShowError(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-danger d-block mb-3"; lblMessage.Visible = true; }
    }
}
