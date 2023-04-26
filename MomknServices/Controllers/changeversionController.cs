using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
//using System.Web.Mvc;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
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
    public class changeversionController : ApiController
    {

        GlobalService gserv = new GlobalService();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
         int UserId = 0;
         int ServId = 63;
        //
        // GET: /UserManagment/

        //public ActionResult Index()
        //{
        //    return View();
        //}
        //public static string ConnectionString
        //{
        //    get
        //    {
        //        return System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        //    }
        //}
        //public string UserManagment(string name, int ID = 1)
        //{
        //    return HttpUtility.HtmlEncode("Hello " + name + ", ID: " + ID);
        //}


        [HttpGet]
       

         public string changeversion(string CenterId,string UserName,string Password,string application_name,string version_number )
        {
            string Deposit_action_type_name = "";
             try
            {

                
                     if (Validates.Authenticate(UserName, Password, CenterId, out UserId))
                     {
                         int ds = DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update app_versions set  version_number='" + version_number.ToString() + "' where application_name='" + application_name + "'");

                         if (ds > 0)
                         {


                             Deposit_action_type_name = "تم تغيير الاصدار بنجاح";

                         }
                         else
                         {
                             Deposit_action_type_name = "خطأ لم يتم تغيير الاصدار";
                         }

                     }
                     else
                     {
                         Deposit_action_type_name = "بيانات غير صحيحه لدى شركه ممكن";
                     }
                        
            }

            catch (System.Exception ex)
            {
                Deposit_action_type_name = ex.Message;
            }

             return Deposit_action_type_name;

        }

   

       
    }
}
