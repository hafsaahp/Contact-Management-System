using System;
using System.Windows.Forms;

namespace ContactManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private const string ValidUsername = "admin";
        private const string ValidPassword = "admin123";

        public LoginForm()
        {
            InitializeComponent();
        }

        /// Login button click. Validates inputs and switches to MainForm.
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string enteredUsername = txtUsername.Text.Trim();
            string enteredPassword = txtPassword.Text.Trim();

            // Ensure both fields are filled in
            if (enteredUsername == "" || enteredPassword == "")
            {
                MessageBox.Show("Please enter username and password.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Compare inputs with hardcoded valid credentials
            if (enteredUsername == ValidUsername && enteredPassword == ValidPassword)
            {
                MainForm mainForm = new MainForm();
                mainForm.Show();

                // when the Main Form is closed, show the Login Form again
                // (This event handler uses a lambda expression to show the login form when the main form closes)
                mainForm.FormClosed += (s, args) => this.Show();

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

        /// Closes the application completely 
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
