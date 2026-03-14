using System;
using System.Drawing;
using System.Windows.Forms;
using KumariCinemaSystem.Models;
using KumariCinemaSystem.DAL;

namespace KumariCinemaSystem
{
    public partial class MovieForm : Form
    {
        private MovieRepository _movieRepository;
        private int _selectedMovieId = 0;

        public MovieForm()
        {
            InitializeComponent();
            _movieRepository = new MovieRepository();
            this.BackColor = Color.FromArgb(245, 246, 250);
        }

        private void MovieForm_Load(object sender, EventArgs e)
        {
            InitializeGridColumns();
            LoadGridData();
        }

        private void InitializeGridColumns()
        {
            dgvMovies.AutoGenerateColumns = false;

            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MovieID", HeaderText = "ID", ReadOnly = true, Width = 50 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Title", ReadOnly = true, Width = 150 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Duration", HeaderText = "Duration (min)", ReadOnly = true, Width = 100 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Language", HeaderText = "Language", ReadOnly = true, Width = 100 });
            dgvMovies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MovieType", HeaderText = "Type", ReadOnly = true, Width = 100 });

            var editCol = new DataGridViewButtonColumn
            {
                Name = "colEdit",
                HeaderText = "Edit",
                Text = "Edit",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvMovies.Columns.Add(editCol);

            var deleteCol = new DataGridViewButtonColumn
            {
                Name = "colDelete",
                HeaderText = "Delete",
                Text = "Delete",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvMovies.Columns.Add(deleteCol);
        }

        private void LoadGridData()
        {
            dgvMovies.DataSource = null;
            dgvMovies.DataSource = _movieRepository.GetAllMovies();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Movie Title is required.");
                return;
            }

            int duration;
            int.TryParse(txtDuration.Text, out duration);

            var movie = new Movie
            {
                Title = txtTitle.Text.Trim(),
                Duration = duration,
                Language = txtLanguage.Text.Trim(),
                MovieType = txtGenre.Text.Trim()
            };

            _movieRepository.InsertMovie(movie);
            LoadGridData();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedMovieId == 0)
            {
                MessageBox.Show("Please select a movie to update.");
                return;
            }

            int duration;
            int.TryParse(txtDuration.Text, out duration);

            var movie = new Movie
            {
                MovieID = _selectedMovieId,
                Title = txtTitle.Text.Trim(),
                Duration = duration,
                Language = txtLanguage.Text.Trim(),
                MovieType = txtGenre.Text.Trim()
            };

            _movieRepository.UpdateMovie(movie);
            LoadGridData();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedMovieId == 0)
            {
                MessageBox.Show("Please select a movie to delete by clicking the Grid or an Edit button first.");
                return;
            }

            DeleteMovieAction(_selectedMovieId);
        }

        private void DeleteMovieAction(int id)
        {
            var confirmResult = MessageBox.Show($"Are you sure to delete this movie?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                _movieRepository.DeleteMovie(id);
                LoadGridData();
                ClearFields();
            }
        }

        private void dgvMovies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvMovies.Rows[e.RowIndex];
                
                // If clicked on Edit or Delete button
                if (dgvMovies.Columns.Contains("colEdit") && e.ColumnIndex == dgvMovies.Columns["colEdit"].Index)
                {
                    PopulateFields(row);
                }
                else if (dgvMovies.Columns.Contains("colDelete") && e.ColumnIndex == dgvMovies.Columns["colDelete"].Index)
                {
                    int id = Convert.ToInt32(row.Cells[0].Value);
                    DeleteMovieAction(id);
                }
                else
                {
                    // Just normal row selection
                    PopulateFields(row);
                }
            }
        }

        private void PopulateFields(DataGridViewRow row)
        {
            _selectedMovieId = Convert.ToInt32(row.Cells[0].Value);
            txtMovieID.Text = _selectedMovieId.ToString();
            txtTitle.Text = row.Cells[1].Value?.ToString();
            txtDuration.Text = row.Cells[2].Value?.ToString();
            txtLanguage.Text = row.Cells[3].Value?.ToString();
            txtGenre.Text = row.Cells[4].Value?.ToString();
        }

        private void ClearFields()
        {
            _selectedMovieId = 0;
            txtMovieID.Text = string.Empty;
            txtTitle.Text = string.Empty;
            txtDuration.Text = string.Empty;
            txtLanguage.Text = string.Empty;
            txtGenre.Text = string.Empty;
        }

        // Add drop shadow like "card layout"
        private void panelCard_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, this.panelCard.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
        }
    }
}
