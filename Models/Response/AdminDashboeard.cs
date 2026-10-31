namespace e_commerce_system.Models.Response
{
    public class AdminDashboardResponse
    {
        public int TotalUsers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalPendingOrders { get; set; }
        public decimal TotalRevenue { get; set; }


public AdminDashboardResponse()
        {
        }
        public AdminDashboardResponse(int totalUsers, int totalProducts, int totalOrders, decimal totalRevenue, int totalPendingOrders)
        {
            TotalUsers = totalUsers;
            TotalProducts = totalProducts;
            TotalOrders = totalOrders;
            TotalRevenue = totalRevenue;
            TotalPendingOrders = totalPendingOrders;
        }
      
    }
}