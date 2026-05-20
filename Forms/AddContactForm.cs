using System;
using System.Windows.Forms;
using ContactManagementSystem.Database;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Forms
{
    public partial class AddContactForm : Form
    {
        private readonly ContactRepository _contactRepository = new ContactRepository();

        public AddContactForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Validates input and inserts a new contact.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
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
                MessageBox.Show("Please enter a valid Gmail address (e.g. example@gmail.com).", "Validation Error");
                return;
            }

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

            Contact contact = new Contact
            {
                FullName = name,
                PhoneNumber = phone,
                Email = email,
                Address = address
            };

            _contactRepository.Insert(contact);

            ClearFields();
            MessageBox.Show("Contact saved successfully!");
        }

        /// <summary>
        /// Clears all input fields.
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }
    }
}
