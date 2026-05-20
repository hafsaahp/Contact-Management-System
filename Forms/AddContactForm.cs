using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Forms
{
    public partial class AddContactForm : Form
    {
        // Instantiating repository to perform database checks and insert records
        private readonly ContactRepository _contactRepository = new ContactRepository();

        public AddContactForm()
        {
            InitializeComponent();
            
            // Populate the Category dropdown options from the static array in ContactRepository
            cmbCategory.Items.AddRange(ContactRepository.DefaultCategories);
            cmbCategory.SelectedIndex = 0; // Default selection to the first item
        }

        /// Saves a new contact 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();
            
            // Retrieve the selected category from the dropdown (default to 'Others' if none selected)
            string category = "Others";
            if (cmbCategory.SelectedItem != null)
            {
                category = cmbCategory.SelectedItem.ToString();
            }

            // VALIDATION CHECKS
            if (name == "")
            {
                MessageBox.Show("Please enter a full name.", "Validation Error");
                return;
            }

            if (phone.Length < 10 || phone.Length > 11)
            {
                MessageBox.Show("Phone number must be 10 or 11 digits.", "Validation Error");
                return;
            }

            if (!email.Contains("@") || !email.ToLower().EndsWith("gmail.com"))
            {
                MessageBox.Show("Please enter a valid Gmail address (e.g., example@gmail.com).", "Validation Error");
                return;
            }

            // DUPLICATE DATABASE CHECKS        
            if (_contactRepository.NameExists(name))
            {
                MessageBox.Show("A contact with this name already exists.", "Duplicate Error");
                return;
            }

            if (_contactRepository.PhoneExists(phone))
            {
                MessageBox.Show("This phone number is already registered.", "Duplicate Error");
                return;
            }
            
            // Create a Contact entity matching our Models/Contact.cs structure
            Contact contact = new Contact
            {
                FullName = name,
                PhoneNumber = phone,
                Email = email,
                Address = address,
                Category = category
            };

            // Run database INSERT query
            _contactRepository.Insert(contact);
            ClearFields();
            MessageBox.Show("Contact saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// Clears all input fields to allow the user to start fresh (this button is labeled 'Clear' on UI).
        private void btnBack_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        /// Resets all controls to their default state.
        private void ClearFields()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            cmbCategory.SelectedIndex = 0;
        }
    }
}
