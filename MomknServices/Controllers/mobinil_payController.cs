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




namespace MomknServices.Controllers
{
    public class mobinil_payController : ApiController
    {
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
       

        public string mobinil_pay(int Get_UserId, int Get_center_id, string name_person, string tele_num, string invoice_tot)
        {
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
            string invid = "";
            string result;
            try
            {
              


                int ServId = 7;
                Single Amount = 0;
                int InvPayed;
                int SCount = 1;
                string ReadFormField = "";
                if (invoice_tot.ToString() == "" || invoice_tot.ToString() == null)
                {
                    Amount = 0;
                }
                else
                {
                    Amount = Single.Parse(invoice_tot);
                }



                ReadFormField = "18=" + tele_num + ",19=" + invoice_tot + ",35=" + name_person;


                string fromfiled = ReadFormField;
                Single cBalance = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetCurrentBalance", Get_center_id).ToString());


                if (Amount < 0)
                    result = "القيمة اقل من او تساوي 0";
                else
                {
                    if (Amount <= cBalance)
                    {

                        //lbalance.Text = "";

                        InvPayed = int.Parse(DB.ExecuteScalar(ConnectionString2, "SendInvoice_mobile",
                                                                  "", "", int.Parse(ServId.ToString()),
                                                                  SCount, Amount, Get_UserId, fromfiled,
                                                                  0).ToString());

                        invid = InvPayed.ToString();

                        if (InvPayed > 0)
                        {

                            result ="نجحت السداد ورقم فاتورتك"+ invid.ToString();
                        }
                        else
                        {
                            result = "غير مسموح لك الأن بالارسال";
                        }

                    }
                    else
                    {
                        result = "رصيدك لايسمح للسداد";
                    }
                }


                return invid.ToString();

            }
            catch (System.Exception ex)
            {
                result = ex.Message.ToString();
                return result;
            }

        }

   

       
    }
}
