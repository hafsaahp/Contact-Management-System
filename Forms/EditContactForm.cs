using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Forms
{
    public partial class EditContactForm : Form
    {
        // Instantiating repository to fetch and update records in SQLite database
        private readonly ContactRepository _contactRepository = new ContactRepository();
        private readonly int _contactId; // Stores the ID of the contact being edited


        /// Constructor receives the selected contact ID from the parent form.
        public EditContactForm(int contactId)
        {
            _contactId = contactId;
            InitializeComponent();
            
            // Add category selections and load the contact's current details
            cmbCategory.Items.AddRange(ContactRepository.DefaultCategories);
            LoadContact();
        }

        /// Retrieves the existing contact record from the database and populates the input fields.
        private void LoadContact()
        {
            Contact contact = _contactRepository.GetById(_contactId);
            
            // close the form if the contact was somehow deleted elsewhere
            if (contact == null)
            {
                MessageBox.Show("Contact not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // Populate form fields with existing database values
            txtFullName.Text = contact.FullName;
            txtPhone.Text = contact.PhoneNumber;
            txtEmail.Text = contact.Email;
            txtAddress.Text = contact.Address;

            // Select the contact's current category in the dropdown box
            string category = "Others";
            if (!string.IsNullOrWhiteSpace(contact.Category))
            {
                category = contact.Category;
            }

            int index = cmbCategory.Items.IndexOf(category);
            if (index >= 0)
            {
                cmbCategory.SelectedIndex = index;
            }
            else
            {
                cmbCategory.SelectedIndex = 0;
            }
        }

        /// Validates inputs and saves the updated details to the database.
        private void btnUpdate_Click(object sender, EventArgs e)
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

            //mVALIDATION CHECKS
            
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
                MessageBox.Show("Please enter a valid Gmail address.", "Validation Error");
                return;
            }

            // DUPLICATE
            
            if (_contactRepository.NameExists(name, _contactId))
            {
                MessageBox.Show("Another contact with this name already exists.", "Duplicate Error");
                return;
            }

            if (_contactRepository.PhoneExists(phone, _contactId))
            {
                MessageBox.Show("This phone number is already registered.", "Duplicate Error");
                return;
            }

            // MODEL CREATION & UPDATE
            
            Contact contact = new Contact
            {
                Id = _contactId,
                FullName = name,
                PhoneNumber = phone,
                Email = email,
                Address = address,
                Category = category
            };

            // Run database UPDATE query
            _contactRepository.Update(contact);
            
            MessageBox.Show("Contact updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close(); 
        }


        /// Cancels editing and closes the form without saving.
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
