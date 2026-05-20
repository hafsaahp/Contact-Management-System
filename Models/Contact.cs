namespace ContactManagementSystem.Models
{
    /// <summary>
    /// Represents one contact record from the Contacts table.
    /// </summary>
    public class Contact
    {
        // Unique identifier for the contact (Primary Key in the database)
        public int Id { get; set; }

        // The contact's full name
        public string FullName { get; set; }

        // The contact's phone number
        public string PhoneNumber { get; set; }

        // The contact's email address
        public string Email { get; set; }

        // The contact's physical address
        public string Address { get; set; }

        // The category of the contact (e.g. Family, Friends, Work)
        public string Category { get; set; }
    }
}
