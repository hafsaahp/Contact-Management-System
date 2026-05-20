using System;
using System.Data;
using System.Windows.Forms;
using ContactManagementSystem.Database;

namespace ContactManagementSystem.Forms
{
    public partial class ViewContactsForm : Form
    {
        private readonly ContactRepository _contactRepository = new ContactRepository();

        public ViewContactsForm()
        {
            InitializeComponent();
        }

        private void ViewContactsForm_Load(object sender, EventArgs e)
        {
            LoadAllContacts();
        }

        /// <summary>
        /// Loads all contacts into the DataGridView.
        /// </summary>
        private void LoadAllContacts()
        {
            BindGrid(_contactRepository.GetAll());
        }

        /// <summary>
        /// Loads contacts filtered by name or phone.
        /// </summary>
        private void LoadSearchResults(string searchText)
        {
            BindGrid(_contactRepository.Search(searchText));
        }

        private void BindGrid(DataTable table)
        {
            dgvContacts.DataSource = table;
            if (dgvContacts.Columns.Contains("Id"))
                dgvContacts.Columns["Id"].Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadSearchResults(txtSearch.Text.Trim());
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAllContacts();
        }

        /// <summary>
        /// Opens edit form for the selected contact (Update).
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Please select a contact to edit.");
                return;
            }

            int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["Id"].Value);
            EditContactForm editForm = new EditContactForm(id);
            editForm.ShowDialog();
            LoadAllContacts();
        }

        /// <summary>
        /// Deletes selected contact after confirmation (hard delete).
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null)
            {
                MessageBox.Show("Please select a contact to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvContacts.CurrentRow.Cells["Id"].Value);

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this contact?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                _contactRepository.Delete(id);
                LoadAllContacts();
                MessageBox.Show("Contact deleted.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
