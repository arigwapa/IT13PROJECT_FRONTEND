namespace crmproj.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "Staff"; // "Admin" or "Staff"
        public DateTime LastActive { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Active"; // "Active" or "Locked"
    }
}