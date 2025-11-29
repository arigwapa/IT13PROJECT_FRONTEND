namespace crmproj.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public int TotalOrders { get; set; }
        public double TotalSpent { get; set; }
        public DateTime LastVisit { get; set; }
        public string Status { get; set; } = "Active"; // Active, Inactive, VIP
        public List<string> Notes { get; set; } = new List<string>();
    }
}