namespace ContactManagementSystem.Models
{
    /// <summary>
    /// Represents one contact record from the Contacts table.
    /// </summary>
    public class Contact
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
