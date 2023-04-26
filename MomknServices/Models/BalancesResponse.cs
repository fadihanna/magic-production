using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models.SwaggerModels
{
    public class BalancesResponse
    {
        public BalancesResponse()
        {
            Balances = new List<BalanceAccount>();
        }

        public decimal TotalAvailableBalance { get; set; }
        public decimal Points { get; set; }
        public decimal TotalBalance { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
        public List<BalanceAccount> Balances { get; set; }
    }
}