
using System.Web.Http;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Text;
using System.Drawing;
using System.IO;
using System.Data;
using MomknServices.Classes;

namespace MomknServices.Controllers
{
    public class ElectronicChargerController : ApiController
    {
        Echarge echarge_log = new Echarge();

    

       

        [HttpGet]
        [Tokenization]
        public Echarge ElectronicCharger(string mobile_no, int value, string network_id, string ChannelId = ""/*, int cent_id = 0, int UserId = 0*/)
        {
           


            echarge_log.Message = "الشحن القديم مغلق قم فقط باستخدام الشحن الجديد";
            echarge_log.Code = "-1";
            echarge_log.Invoice_num = "-1";

            return echarge_log;



        }
    }
}
