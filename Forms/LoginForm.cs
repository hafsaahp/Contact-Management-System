using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepository = new UserRepository();

        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Validates credentials against the Users table and opens the main menu.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string enteredUsername = txtUsername.Text.Trim();
            string enteredPassword = txtPassword.Text.Trim();

            if (enteredUsername == "" || enteredPassword == "")
            {
                MessageBox.Show("Please enter username and password.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = _userRepository.ValidateLogin(enteredUsername, enteredPassword);

            if (user != null)
            {
                AppSession.CurrentUser = user;

                MainForm mainForm = new MainForm();
                mainForm.Show();
                mainForm.FormClosed += (s, args) =>
                {
                    AppSession.CurrentUser = null;
                    this.Show();
                };
                this.Hide();
            }
            else
            {
                MessageBox.Show("Incorrect username or password. Please try again.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Closes the entire application.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
