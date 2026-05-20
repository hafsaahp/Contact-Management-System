using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;

namespace ContactManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        // Instantiating repository to pull dashboard stats from SQLite database
        private readonly ContactRepository _contactRepository = new ContactRepository();

        public MainForm()
        {
            InitializeComponent();
        }

        /// Updates the contact counters.
        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        /// Opens the "Add Contact" form 
        private void btnAddContacts_Click(object sender, EventArgs e)
        {
            AddContactForm addForm = new AddContactForm();
            
            // ShowDialog() pauses execution here until the AddContactForm is closed.
            addForm.ShowDialog();
            RefreshDashboard();
        }

        /// Opens the "View Contacts" grid form.
        private void btnViewContacts_Click(object sender, EventArgs e)
        {
            ViewContactsForm viewForm = new ViewContactsForm();       
            viewForm.ShowDialog();
            RefreshDashboard();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// Queries the SQLite database for the total number of records and updates the header text label.
        private void RefreshDashboard()
        {
            int contactCount = _contactRepository.GetTotalCount();
            lblTitle.Text = "Contact Management System\r\n\r\n" +
                            "Total Contacts: " + contactCount;
        }
    }
}
