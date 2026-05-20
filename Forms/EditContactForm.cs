using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Forms
{
    public partial class EditContactForm : Form
    {
        private readonly ContactRepository _contactRepository = new ContactRepository();
        private readonly int _contactId;

        public EditContactForm(int contactId)
        {
            _contactId = contactId;
            InitializeComponent();
            LoadContact();
        }

        /// <summary>
        /// Loads existing contact data into text boxes.
        /// </summary>
        private void LoadContact()
        {
            Contact contact = _contactRepository.GetById(_contactId);
            if (contact == null)
            {
                MessageBox.Show("Contact not found.");
                Close();
                return;
            }

            txtFullName.Text = contact.FullName;
            txtPhone.Text = contact.PhoneNumber;
            txtEmail.Text = contact.Email;
            txtAddress.Text = contact.Address;
        }

        /// <summary>
        /// Validates and saves updated contact.
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Please enter a full name.");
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

            Contact contact = new Contact
            {
                Id = _contactId,
                FullName = name,
                PhoneNumber = phone,
                Email = email,
                Address = address
            };

            _contactRepository.Update(contact);
            MessageBox.Show("Contact updated successfully!");
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
