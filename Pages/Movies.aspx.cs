using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class Movies : System.Web.UI.Page
    {
        private MovieRepository _repo = new MovieRepository();

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
        private void BindGrid() { gvMovies.DataSource = _repo.GetAllMovies(); gvMovies.DataBind(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int duration;
            int.TryParse(txtDuration.Text, out duration);

            _repo.InsertMovie(new Movie { 
                Title = txtTitle.Text, 
                MovieType = txtGenre.Text, 
                Duration = duration, 
                Language = txtLanguage.Text
            });
            ShowMessage("Movie saved successfully."); ClearFields(); BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtMovieID.Text, out id)) {
                int duration;
                int.TryParse(txtDuration.Text, out duration);

                _repo.UpdateMovie(new Movie { 
                    MovieID = id, 
                    Title = txtTitle.Text, 
                    MovieType = txtGenre.Text, 
                    Duration = duration, 
                    Language = txtLanguage.Text
                });
                ShowMessage("Information updated."); ClearFields(); BindGrid();
            } else ShowError("Select a movie to update.");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try {
                int id;
                if (int.TryParse(txtMovieID.Text, out id)) {
                    _repo.DeleteMovie(id); ShowMessage("Movie record deleted."); ClearFields(); BindGrid();
                } else ShowError("Select a movie to delete.");
            } catch (Exception ex) {
                ShowError(ex.Message);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        protected void gvMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvMovies.SelectedDataKey.Value;
            var m = _repo.GetMovieById(id);
            if (m != null) {
                txtMovieID.Text = m.MovieID.ToString();
                txtTitle.Text = m.Title;
                txtGenre.Text = m.MovieType;
                txtDuration.Text = m.Duration.ToString();
                txtLanguage.Text = m.Language;
            }
        }

        private void ClearFields() { txtMovieID.Text = ""; txtTitle.Text = ""; txtGenre.Text = ""; txtDuration.Text = ""; txtLanguage.Text = ""; lblMessage.Visible = false; }
        private void ShowMessage(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-success d-block mb-3"; lblMessage.Visible = true; }
        private void ShowError(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-danger d-block mb-3"; lblMessage.Visible = true; }
    }
}
