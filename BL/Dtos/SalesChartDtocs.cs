using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class SalesChartDto
    {
        public List<string> Labels { get; set; } // الأيام أو الشهور (مثلاً: "14 Jul", "15 Jul")
        public List<decimal> RevenueData { get; set; } // قيم الإيرادات
        public List<int> SalesCountData { get; set; } // عدد الطلبات
        public decimal TotalRevenue { get; set; } // الإجمالي الكلي للرقم الكبير
        public int TotalOrders { get; set; } // إجمالي الطلبات للرقم الكبير
    }
}
