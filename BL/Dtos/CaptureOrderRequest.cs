using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class CaptureOrderRequest
    {
        public string OrderId { get; set; }        // رقم المعاملة اللي جاي من PayPal
        public Guid SystemOrderId { get; set; }   // رقم الأوردر الخاص بسيستمك (TbOrder)
        public decimal Amount { get; set; }       // المبلغ المراد تسجيله في الداتابيز
        public string Currency { get; set; } = "USD";
    }
}