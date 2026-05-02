namespace Dar_Estate.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int PendingProperties { get; set; }
        public int ApprovedProperties { get; set; }
        public int TotalUsers { get; set; }
        public int TotalAgents { get; set; }
        public int TotalMessages { get; set; }
        public int PropertiesForSale { get; set; }
        public int PropertiesForRent { get; set; }

        public List<Property> RecentPendingProperties { get; set; } = new();
        public List<ApplicationUser> RecentUsers { get; set; } = new();
    }
}
