using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class Showtimes : System.Web.UI.Page
    {
        private ShowtimeRepository _repo = new ShowtimeRepository();
        private MovieRepository _movieRepo = new MovieRepository();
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
            var movies = _movieRepo.GetAllMovies();
            ddlMovie.Items.Clear();
            ddlMovie.Items.Add(new ListItem("-- Select Movie --", "0"));
            foreach (var m in movies) ddlMovie.Items.Add(new ListItem(m.Title, m.MovieID.ToString()));

            var halls = _hallRepo.GetAllHalls();
            ddlHall.Items.Clear();
            ddlHall.Items.Add(new ListItem("-- Select Hall --", "0"));
            foreach (var h in halls) ddlHall.Items.Add(new ListItem(h.HallNumber, h.HallID.ToString()));
        }

        private void BindGrid() { gvShowtimes.DataSource = _repo.GetAllShowtimes(); gvShowtimes.DataBind(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            DateTime startTime; 
            DateTime.TryParse(txtShowDate.Text + " " + txtStartTime.Text, out startTime);

            _repo.InsertShowtime(new Showtime { 
                MovieID = int.Parse(ddlMovie.SelectedValue), 
                HallID = int.Parse(ddlHall.SelectedValue),
                StartTime = startTime
            });
            ShowMessage("Showtime scheduled successfully."); ClearFields(); BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtShowID.Text, out id)) {
                DateTime startTime; 
                DateTime.TryParse(txtShowDate.Text + " " + txtStartTime.Text, out startTime);

                _repo.UpdateShowtime(new Showtime { 
                    ShowtimeID = id, 
                    MovieID = int.Parse(ddlMovie.SelectedValue), 
                    HallID = int.Parse(ddlHall.SelectedValue),
                    StartTime = startTime
                });
                ShowMessage("Showtime updated."); ClearFields(); BindGrid();
            } else ShowError("Select a showtime to update.");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtShowID.Text, out id)) {
                _repo.DeleteShowtime(id); ShowMessage("Showtime deleted."); ClearFields(); BindGrid();
            } else ShowError("Select a showtime to delete.");
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        protected void gvShowtimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvShowtimes.SelectedDataKey.Value;
            var s = _repo.GetShowtimeById(id);
            if (s != null) {
                txtShowID.Text = s.ShowtimeID.ToString();
                ddlMovie.SelectedValue = s.MovieID.ToString();
                ddlHall.SelectedValue = s.HallID.ToString();
                txtShowDate.Text = s.StartTime.ToString("yyyy-MM-dd");
                txtStartTime.Text = s.StartTime.ToString("HH:mm");
            }
        }

        private void ClearFields() { txtShowID.Text = ""; ddlMovie.SelectedIndex = 0; ddlHall.SelectedIndex = 0; txtShowDate.Text = ""; txtStartTime.Text = ""; lblMessage.Visible = false; }
        private void ShowMessage(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-success d-block mb-3"; lblMessage.Visible = true; }
        private void ShowError(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-danger d-block mb-3"; lblMessage.Visible = true; }
    }
}
