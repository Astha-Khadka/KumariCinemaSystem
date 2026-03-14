using System;
using System.Windows.Forms;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class User : Form
    {
        private UserRepository _userRepository;
        private int _selectedUserId = 0;

        public User()
        {
            InitializeComponent();
            _userRepository = new UserRepository();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadGridData();
        }

        private void LoadGridData()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = _userRepository.GetAllUsers();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("User Name is required.");
                return;
            }

            var user = new Models.User
            {
                UserName = txtUserName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            _userRepository.InsertUser(user);
            LoadGridData();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                MessageBox.Show("Please select a user to update.");
                return;
            }

            var user = new Models.User
            {
                UserId = _selectedUserId,
                UserName = txtUserName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Email = txtEmail.Text.Trim()
            };

            _userRepository.UpdateUser(user);
            LoadGridData();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                _userRepository.DeleteUser(_selectedUserId);
                LoadGridData();
                ClearFields();
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                _selectedUserId = Convert.ToInt32(row.Cells["UserId"].Value);
                txtUserName.Text = row.Cells["UserName"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        private void ClearFields()
        {
            txtUserName.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtEmail.Text = string.Empty;
            _selectedUserId = 0;
        }
    }
}
