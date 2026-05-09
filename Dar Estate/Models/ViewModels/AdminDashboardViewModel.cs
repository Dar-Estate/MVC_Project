namespace Dar_Estate.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int PendingProperties { get; set; }
        public int ApprovedProperties { get; set; }
        public int TotalUsers { get; set; }
        public int TotalBuyers { get; set; }
        public int TotalSellers { get; set; }
        public int TotalMessages { get; set; }
        public int PropertiesForSale { get; set; }
        public int PropertiesForRent { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }

        public List<Property> RecentPendingProperties { get; set; } = new();
        public List<ApplicationUser> RecentUsers { get; set; } = new();
    }
}
