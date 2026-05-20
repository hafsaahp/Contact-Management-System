namespace ContactManagementSystem.Models
{
    /// <summary>
    /// Represents one application user for login and user management.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
}
