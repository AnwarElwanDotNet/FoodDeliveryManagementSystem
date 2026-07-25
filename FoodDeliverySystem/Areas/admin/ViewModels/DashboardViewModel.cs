using BL.Dtos;
using Domain;

namespace FoodDeliverySystem.Areas.admin.ViewModels
{
    public class DashboardViewModel
    {
        public int TodayOrdersCount { get; set; }
        public decimal TodayRevenue { get; set; }
        public int ActiveOrdersCount { get; set; }
        public int DeliveredOrdersCount { get; set; }
        public IEnumerable<VwOrder> RecentOrders { get; set; } = new List<VwOrder>();
        public SalesChartDto SalesStatistics { get; set; } = new SalesChartDto();
    }
}
