using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class Waffarha
    {
    }
    public class WaffarhaCheckVoucher
    {
        public string auth_key { get; set; }
        public int serial_number { get; set; }
        public string coupon { get; set; }
    }
    public class WaffarhaCheckVoucherRequest
    {
        public string Language = "ar";

        public string Coupon { get; set; }
    }
    public class WaffarhaActiveVoucherRequest
    {
        public string Language = "ar";
        public string BillingAccount { get; set; }
        public string Coupon { get; set; }
        public int Brn = 0;
    }
    public class WaffarhaActiveVoucher : WaffarhaCheckVoucher
    {
        public string transaction_id { get; set; }
        public string user_mobile { get; set; }
    }

    public class WaffarhaResponse
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public decimal Amount { get; set; }
        public string CouponType = "";
        public string StartDate = "";
        public string EndDate = "";
        public string OfferName = "";
        public string TransactionId = "";

        public int Brn { get; set; }
        public DateTime ServerDate = DateTime.Parse(DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss"));
        public DateTime TransactionDate = DateTime.Parse(DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss"));
    }


}