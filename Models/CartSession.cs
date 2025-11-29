namespace crmproj.Models
{
    public class CartSession
    {
        public string SessionId { get; set; } = "";
        public string CustomerName { get; set; } = "Guest"; // "Guest" or Name
        public string Email { get; set; } = ""; // Empty if guest hasn't entered it
        public int ItemCount { get; set; }
        public double CartValue { get; set; }
        public DateTime LastActive { get; set; }
        public string Status { get; set; } = "Active"; // Active, Idle, Abandoned
        public string CurrentPage { get; set; } = "/shop";
        
        // The actual items in their cart
        public List<string> CartItems { get; set; } = new List<string>();
    }
}