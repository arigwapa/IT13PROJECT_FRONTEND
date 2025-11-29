using System;
using System.Collections.Generic;

namespace crmproj.Services
{
    // This static class acts as a temporary database so both pages can see the same data.
    public static class DataStore
    {
        public static List<EmailCampaign> Campaigns { get; set; } = new List<EmailCampaign>
        {
            new EmailCampaign
            {
                Id = 1,
                Name = "Black Friday Pre-Sale",
                Subject = "Exclusive Early Access 🖤",
                Body = "Hi {Name}...",
                Audience = "VIP Customers",
                Status = "Sent",
                SentDate = DateTime.Now.AddDays(-5),
                Recipients = 85,
                Opened = 70,
                Clicked = 45
            },
            new EmailCampaign
            {
                Id = 2,
                Name = "Abandoned Cart Nudge",
                Subject = "You forgot something!",
                Body = "Hi {Name}...",
                Audience = "Abandoned Cart Users",
                Status = "Sent",
                SentDate = DateTime.Now.AddDays(-1),
                Recipients = 12,
                Opened = 8,
                Clicked = 2
            }
        };
    }

    public class EmailCampaign
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Subject { get; set; } = "";
        public string Body { get; set; } = "";
        public string Audience { get; set; } = "";
        public string Status { get; set; } = "Draft"; // Sent, Draft, Scheduled
        public DateTime SentDate { get; set; }
        public int Recipients { get; set; }
        public int Opened { get; set; }
        public int Clicked { get; set; }
    }
}
