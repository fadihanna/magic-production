using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using MomknServices.Models;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Web.Script.Serialization;
using MomknServices.Classes;


namespace MomknServices.Controllers
{
    public class ReturnServicesTedataController : ApiController
    {




        [HttpGet]
        [Tokenization]

        public ServList Get(string Language = "ar")
        {

            ServList balList = new ServList();
            try
            {

                string js_file = "";

                var client = new WebClient();
                client.Encoding = Encoding.UTF8;
                var url = "http://10.90.3.150:7001/TEData/service/GetTopUpPackages?user_name=tony&password=1234&serviceName=ADSL";


                var content = client.DownloadString(url);

                byte[] bytes = Encoding.Default.GetBytes(content);

                js_file = Encoding.UTF8.GetString(bytes);

                JObject o = JObject.Parse(js_file);

                if (o["Code"].ToString() != "200")
                {
                    Serv log_ver = new Serv();
                    log_ver.Name = "الخدمة غير متوفرة الأن";
                    log_ver.Value_money = "0";
                    log_ver.Deduct = "0";
                    log_ver.Service_ID = "-1";
                    log_ver.Provider ="شحن طلقة";
                    log_ver.Status_code = "-1";
                    log_ver.Status_message = "fail";
                    balList.Services.Add(log_ver);

                   
                }

                else
                {


                    var list = new JavaScriptSerializer().Deserialize<List<Packages>>(o["Packages"].ToString());

                    foreach (var kv in list)
                    {
                       

                        Serv log_ver = new Serv();

                        log_ver.Name = kv.name;
                        log_ver.Value_money =Math.Round( double.Parse(kv.amount),2).ToString();
                        log_ver.Deduct = Math.Round(double.Parse(kv.amount), 2).ToString();
                        log_ver.Service_ID = Math.Round(double.Parse(kv.amount), 2).ToString();
                        log_ver.Provider ="شحن طلقة";
                        log_ver.Status_code = "200";
                        log_ver.Status_message = "success";
                        balList.Services.Add(log_ver);



                    }




                }




             





            }
            catch (System.Exception ex)
            {


            }

            return balList;

        }



     
   

       
    }
}
