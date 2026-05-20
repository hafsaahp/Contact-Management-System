using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;

namespace ContactManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        private readonly ContactRepository _contactRepository = new ContactRepository();
        private readonly UserRepository _userRepository = new UserRepository();

        public MainForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Loads dashboard counts and applies role-based button visibility.
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            int contactCount = _contactRepository.GetTotalCount();
            int userCount = _userRepository.GetTotalCount();
            string role = AppSession.CurrentUser != null ? AppSession.CurrentUser.Role : "Guest";

            lblTitle.Text = "Contact Management System\r\n\r\n" +
                            "Total Contacts: " + contactCount + "\r\n" +
                            "Total Users: " + userCount + "\r\n" +
                            "Logged in as: " + (AppSession.CurrentUser?.Username ?? "") +
                            " (" + role + ")";

            btnManageUsers.Visible = AppSession.IsAdmin;
        }

        private void btnAddContacts_Click(object sender, EventArgs e)
        {
            AddContactForm addForm = new AddContactForm();
            addForm.ShowDialog();
            RefreshDashboard();
        }

        private void btnViewContacts_Click(object sender, EventArgs e)
        {
            ViewContactsForm viewForm = new ViewContactsForm();
            viewForm.ShowDialog();
            RefreshDashboard();
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            if (!AppSession.IsAdmin)
            {
                MessageBox.Show("Only Admin can manage users.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserManagementForm userForm = new UserManagementForm();
            userForm.ShowDialog();
            RefreshDashboard();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ContactReportForm reportForm = new ContactReportForm();
            reportForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Refreshes dashboard statistics on the title label.
        /// </summary>
        private void RefreshDashboard()
        {
            int contactCount = _contactRepository.GetTotalCount();
            int userCount = _userRepository.GetTotalCount();
            string role = AppSession.CurrentUser != null ? AppSession.CurrentUser.Role : "Guest";

            lblTitle.Text = "Contact Management System\r\n\r\n" +
                            "Total Contacts: " + contactCount + "\r\n" +
                            "Total Users: " + userCount + "\r\n" +
                            "Logged in as: " + (AppSession.CurrentUser?.Username ?? "") +
                            " (" + role + ")";
        }
    }
}
