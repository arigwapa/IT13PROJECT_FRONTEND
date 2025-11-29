namespace crmproj.Models
{
    public class EmailCampaign
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Body { get; set; } = ""; 
        public string Audience { get; set; } = "All Customers";
        public DateTime SentDate { get; set; }
        public int Recipients { get; set; }
        public int Opened { get; set; }
        public int Clicked { get; set; }
        public string Status { get; set; } = "Draft";
    }
}