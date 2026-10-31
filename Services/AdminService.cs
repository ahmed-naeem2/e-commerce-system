using e_commerce_system.Context;
using e_commerce_system.Enum;
using e_commerce_system.Models;
using e_commerce_system.Models.Response;
using Microsoft.EntityFrameworkCore;

namespace e_commerce_system.Services
{
    public class AdminService 
    {
        private readonly MainAppDbContet _context;

        public AdminService(MainAppDbContet context)
        {
            _context = context;
        }
private(DateTime start,DateTime end)GetDateRange(DashboardPeriod period)

        {
             DateTime now = DateTime.Now;
    DateTime today = now.Date;

    return period switch
    {
        DashboardPeriod.Today =>
            (today, now),

        DashboardPeriod.Yesterday =>
            (today.AddDays(-1), today),

        DashboardPeriod.Last2Days =>
            (today.AddDays(-1), now),

        DashboardPeriod.Last7Days =>
            (today.AddDays(-6), now),

        DashboardPeriod.Last30Days =>
            (today.AddDays(-29), now),

        DashboardPeriod.ThisMonth =>
            (new DateTime(today.Year, today.Month, 1), now),

        DashboardPeriod.ThisYear =>
            (new DateTime(today.Year, 1, 1), now),

        _ => (today, now)
    };


            
        }


      public async Task<AdminDashboardResponse> GetDashboardDataAsync(DashboardPeriod period)
        {
            var (startDate, endDate) = GetDateRange(period);

            var totalUsers =await _context.Users.CountAsync();

            var totalProducts = await _context.Products.CountAsync();
            var totalOrders = await _context.Orders.CountAsync(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate&& o.Status == OrderStatus.Completed);
            var totalRevenue = await _context.Orders
                .Where(o => o.CreatedAt >= startDate && o.CreatedAt <= endDate&& o.Status == OrderStatus.Completed)
                .SumAsync(o => (decimal?)o.TotalAmount)??0;

                var totalPendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.PendingPayment);

            return new AdminDashboardResponse
            {
                TotalUsers = totalUsers,
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                TotalPendingOrders = totalPendingOrders
            };
        } 
    }
}