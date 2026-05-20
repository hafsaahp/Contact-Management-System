using System;
using System.Data;
using System.Windows.Forms;
using ContactManagementSystem.Database;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Forms
{
    public partial class UserManagementForm : Form
    {
        private readonly UserRepository _userRepository = new UserRepository();
        private int _selectedUserId;

        public UserManagementForm()
        {
            InitializeComponent();
        }

        private void UserManagementForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("User");
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = _userRepository.GetAll();
            if (dgvUsers.Columns.Contains("Id"))
                dgvUsers.Columns["Id"].Visible = false;
            if (dgvUsers.Columns.Contains("Password"))
                dgvUsers.Columns["Password"].Visible = false;
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
                return;

            _selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
            txtUsername.Text = dgvUsers.CurrentRow.Cells["Username"].Value?.ToString() ?? "";
            txtPassword.Text = dgvUsers.CurrentRow.Cells["Password"].Value?.ToString() ?? "";
            cmbRole.Text = dgvUsers.CurrentRow.Cells["Role"].Value?.ToString() ?? "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text.Trim();

            if (username == "" || password == "" || role == "")
            {
                MessageBox.Show("Please fill username, password, and role.");
                return;
            }

            if (_userRepository.UsernameExists(username))
            {
                MessageBox.Show("Username already exists.");
                return;
            }

            _userRepository.Insert(new User { Username = username, Password = password, Role = role });
            ClearFields();
            LoadUsers();
            MessageBox.Show("User added.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                MessageBox.Show("Select a user from the grid first.");
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = cmbRole.Text.Trim();

            if (username == "" || password == "" || role == "")
            {
                MessageBox.Show("Please fill username, password, and role.");
                return;
            }

            if (_userRepository.UsernameExists(username, _selectedUserId))
            {
                MessageBox.Show("Another user with this username already exists.");
                return;
            }

            _userRepository.Update(new User
            {
                Id = _selectedUserId,
                Username = username,
                Password = password,
                Role = role
            });

            LoadUsers();
            MessageBox.Show("User updated.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0)
            {
                MessageBox.Show("Select a user from the grid first.");
                return;
            }

            if (AppSession.CurrentUser != null && AppSession.CurrentUser.Id == _selectedUserId)
            {
                MessageBox.Show("You cannot delete the account you are logged in with.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                _userRepository.Delete(_selectedUserId);
                ClearFields();
                LoadUsers();
                MessageBox.Show("User deleted.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearFields()
        {
            _selectedUserId = 0;
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }
    }
}
