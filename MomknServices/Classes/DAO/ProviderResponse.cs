using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Classes.DAO
{
    public class ProviderResponse
    {
        public int StatusCode { get; set; }
        public int Code { get; set; }
        public string Message { get; set; }
    }
}