using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class Users : System.Web.UI.Page
    {
        private UserRepository _repo = new UserRepository();

        protected void Page_Load(object sender, EventArgs e) { if (!IsPostBack) BindGrid(); }
        private void BindGrid() { gvUsers.DataSource = _repo.GetAllUsers(); gvUsers.DataBind(); }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            _repo.InsertUser(new Models.User { UserName = txtFullName.Text, Email = txtEmail.Text, Phone = txtPhone.Text, Address = txtAddress.Text });
            ShowMessage("User saved successfully."); ClearFields(); BindGrid();
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtUserID.Text, out id)) {
                _repo.UpdateUser(new Models.User { UserId = id, UserName = txtFullName.Text, Email = txtEmail.Text, Phone = txtPhone.Text, Address = txtAddress.Text });
                ShowMessage("User updated."); ClearFields(); BindGrid();
            } else ShowError("Select a user.");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtUserID.Text, out id)) { _repo.DeleteUser(id); ShowMessage("User deleted."); ClearFields(); BindGrid(); }
            else ShowError("Select a user.");
        }

        protected void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        protected void gvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = (int)gvUsers.SelectedDataKey.Value;
            var u = _repo.GetUserById(id);
            if (u != null) {
                txtUserID.Text = u.UserId.ToString(); txtFullName.Text = u.UserName; txtEmail.Text = u.Email;
                txtPhone.Text = u.Phone; txtAddress.Text = u.Address; txtRegDate.Text = u.CreatedAt.ToShortDateString();
            }
        }

        private void ClearFields() { txtUserID.Text = ""; txtFullName.Text = ""; txtEmail.Text = ""; txtPhone.Text = ""; txtAddress.Text = ""; txtRegDate.Text = ""; lblMessage.Visible = false; }
        private void ShowMessage(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-success d-block mb-3"; lblMessage.Visible = true; }
        private void ShowError(string msg) { lblMessage.Text = msg; lblMessage.CssClass = "alert alert-danger d-block mb-3"; lblMessage.Visible = true; }
    }
}
