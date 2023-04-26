using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Models
{
    public class Location
    {
        public class LocationRequest
        {
            public string Longitude  { get; set; }
            public string Latitude { get; set; }
            public string Language = "ar";
        }
        public class LocationResponse
        {
            public int Code { get; set; }
            public string Message { get; set; }
        }
    }
}