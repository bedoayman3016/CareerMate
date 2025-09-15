using System;
using System.Collections.Generic;

namespace CareerMate.Models
{
    public class HomeDashboardViewModel
    {
        public string? CurrentUserName { get; set; }

        public int CompaniesCount { get; set; }
        public int JobsCount { get; set; }
        public int ApplicationsCount { get; set; }

        // اختياري: آخر 5 وظائف
        public List<SimpleJobItem> LatestJobs { get; set; } = new();
    }

    public class SimpleJobItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? CompanyName { get; set; }
        public DateTime PostedAt { get; set; }
    }
}
