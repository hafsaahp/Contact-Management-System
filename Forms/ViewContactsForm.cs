using System;
using System.Data;
using System.Windows.Forms;
using ContactManagementSystem.Database;

namespace ContactManagementSystem.Forms
{
    public partial class ViewContactsForm : Form
    {
        // Instantiating repository to run search/delete operations against the SQLite database
        private readonly ContactRepository _contactRepository = new ContactRepository();

        public ViewContactsForm()
        {
            InitializeComponent();
        }

        /// Populates the Category dropdown filter box and pulls initial data.
        private void ViewContactsForm_Load(object sender, EventArgs e)
        {
            cmbCategoryFilter.Items.Add("All Categories");
            cmbCategoryFilter.Items.AddRange(ContactRepository.DefaultCategories);
            cmbCategoryFilter.SelectedIndex = 0; // Default filter to show 'All Categories'
            LoadAllContacts();
        }

        /// Fetches all contacts from the database and binds them to the data grid.
        private void LoadAllContacts()
        {
            BindGrid(_contactRepository.GetAll());
        }

        /// Gathers input criteria (text keyword + category) and binds the query results to the grid.
        private void LoadSearchResults(string searchText)
        {
            // Retrieve the selected category filter from the dropdown (default to 'All Categories' if none selected)
            string categoryFilter = "All Categories";
            if (cmbCategoryFilter.SelectedItem != null)
            {
                categoryFilter = cmbCategoryFilter.SelectedItem.ToString();
            }
            
            // Query database matching keyword and selected category filter
            BindGrid(_contactRepository.Search(searchText, categoryFilter));
        }

        private void BindGrid(DataTable table)
        {
            dgvContacts.DataSource = table;
            
            // Hide the 'Id' column to keep the UI looking clean and professional
            if (dgvContacts.Columns.Contains("Id"))
            {
                dgvContacts.Columns["Id"].Visible = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSearchResults(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategoryFilter.SelectedIndex = 0;
            LoadAllContacts();
        }

        /// Handles Edit button click: Opens the Edit form for the currently selected contact.
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Make sure the user has selected a row in the Grid view
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Please select a contact to edit.", "Selection Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve the database unique 'Id' value from the selected row cell
            int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["Id"].Value);
            
            // Open the Edit screen passing the selected record ID
            EditContactForm editForm = new EditContactForm(id);
            editForm.ShowDialog();
            LoadAllContacts();
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Make sure a row is selected
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Please select a contact to delete.", "Selection Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Retrieve the record ID of the contact
            int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["Id"].Value);

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this contact?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                // Execute DELETE query
                _contactRepository.Delete(id);
                LoadAllContacts();
                MessageBox.Show("Contact deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
