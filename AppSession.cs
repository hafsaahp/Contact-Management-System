using ContactManagementSystem.Models;

namespace ContactManagementSystem
{
    /// <summary>
    /// Stores the currently logged-in user for role-based access between forms.
    /// </summary>
    public static class AppSession
    {
        public static User CurrentUser { get; set; }

        public static bool IsAdmin =>
            CurrentUser != null &&
            string.Equals(CurrentUser.Role, "Admin", System.StringComparison.OrdinalIgnoreCase);
    }
}
