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
using MomknServices.Models;



namespace MomknServices.Controllers
{
    public class CheckVersionController : ApiController
    {

        VersionAction log_ver = new VersionAction();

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
     

        public VersionAction CheckVersion(string App_Name)
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
            
            try
            {



                SqlDataReader rdr = DB.ExecuteReader(ConnectionString2, CommandType.Text, "select * from app_versions where application_name='" + App_Name + "'");


                if (rdr.Read())
                {
                    log_ver.Application_name = rdr["application_name"].ToString();
                    log_ver.Version_number = rdr["version_number"].ToString();
                    log_ver.Status_code = "200";
                    log_ver.Status_message = "Version Exists";
                }
                else
                {
                    log_ver.Application_name ="";
                    log_ver.Version_number = "";
                    log_ver.Status_code = "-1";
                    log_ver.Status_message = "Version Not Exists";
                }


              

            }
            catch (System.Exception ex)
            {
                log_ver.Application_name = "";
                log_ver.Version_number = "";
                log_ver.Status_code = "-2";
                log_ver.Status_message = "Version Not Exists";
               
            }

            return log_ver;

        }

   

       
    }
}
