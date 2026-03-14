using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class TheaterCityHall : System.Web.UI.Page
    {
        private HallRepository _repo = new HallRepository();

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
        private void BindGrid() { gvTheaters.DataSource = _repo.GetAllHalls(); gvTheaters.DataBind(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int capacity, theatreId;
            int.TryParse(txtCapacity.Text, out capacity);
            int.TryParse(txtTheatreID.Text, out theatreId);

            _repo.InsertHall(new Hall { 
                HallNumber = txtHallNumber.Text, 
                Capacity = capacity, 
                Facilities = txtFacilities.Text, 
                TheatreID = theatreId
            });
            ShowMessage("Theater hall saved."); ClearFields(); BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtHallID.Text, out id)) {
                int capacity, theatreId;
                int.TryParse(txtCapacity.Text, out capacity);
                int.TryParse(txtTheatreID.Text, out theatreId);

                _repo.UpdateHall(new Hall { 
                    HallID = id, 
                    HallNumber = txtHallNumber.Text, 
                    Capacity = capacity, 
                    Facilities = txtFacilities.Text, 
                    TheatreID = theatreId
                });
                ShowMessage("Information updated."); ClearFields(); BindGrid();
            } else ShowError("Select a theater hall to update.");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtHallID.Text, out id)) {
                _repo.DeleteHall(id); ShowMessage("Theater hall deleted."); ClearFields(); BindGrid();
            } else ShowError("Select a row to delete.");
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        protected void gvTheaters_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvTheaters.SelectedDataKey.Value;
            var h = _repo.GetHallById(id);
            if (h != null) {
                txtHallID.Text = h.HallID.ToString();
                txtTheatreID.Text = h.TheatreID.ToString();
                txtFacilities.Text = h.Facilities;
                txtHallNumber.Text = h.HallNumber;
                txtCapacity.Text = h.Capacity.ToString();
            }
        }

        private void ClearFields() { txtHallID.Text = ""; txtTheatreID.Text = ""; txtFacilities.Text = ""; txtHallNumber.Text = ""; txtCapacity.Text = ""; lblMessage.Visible = false; }
        private void ShowMessage(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-success d-block mb-3"; lblMessage.Visible = true; }
        private void ShowError(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-danger d-block mb-3"; lblMessage.Visible = true; }
    }
}
