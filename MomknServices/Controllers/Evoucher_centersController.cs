using System;
using System.Collections.Generic;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class Evoucher_centersController : ApiController
    {
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        DataTable DtMsg;
        Evoucher echarge_log = new Evoucher();



        [HttpGet]
        [Tokenization]

        public List<Evoucher> Evoucher_centers(/*String UserName, string Password, string CenterID, */string transactionId, string fromDate, string toDate, string Language = "")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            SqlConnection conn = new SqlConnection
           (System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString);


            List<Evoucher> vou = new List<Evoucher>();


            try
            {





                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                echarge_log.BalanceNow = DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "GetCurrentBalance", LoginedUser.AccountID).ToString();


                SqlCommand cmd = new SqlCommand("GetBalancevoucher_mobiwire", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CenterID", LoginedUser.AccountID);
                cmd.Parameters.AddWithValue("@transactionId", transactionId);
                cmd.Parameters.AddWithValue("@fromDate", fromDate);
                cmd.Parameters.AddWithValue("@toDate", toDate);
                DataTable dt = new DataTable();
                SqlDataAdapter adapt = new SqlDataAdapter(cmd);
                adapt.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {


                        Evoucher couc = new Evoucher();

                        couc.Service_name = "كارت " + dt.Rows[i]["provider_company"].ToString();
                        couc.Invoice_num = dt.Rows[i]["Id"].ToString();
                        couc.Voucher_num = dt.Rows[i]["voucher_number"].ToString();
                        couc.Serial = dt.Rows[i]["serial_number"].ToString();
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                        couc.Mobile = dt.Rows[i]["mobile_number"].ToString();
                        couc.AddedTime = dt.Rows[i]["AddedTime"].ToString();
                        couc.Code = "200";
                        couc.Message = "حركة كارت مسدد";


                        couc.Value = dt.Rows[i]["invoice_price"].ToString();


                        vou.Add(couc);
                    }
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }
                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                    echarge_log.Voucher_num = "-1";
                    echarge_log.Serial = "-1";
                    vou.Add(echarge_log);
                }


                //}
                //else
                //{
                //    echarge_log.Message = "بيانات المركز غير صحيحة ";
                //    echarge_log.Voucher_num = "-1";
                //    echarge_log.Serial = "-1";
                //    vou.Add(echarge_log);

                //}


            }
            catch (System.Exception ex)
            {

                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
                echarge_log.Voucher_num = "-1";
                echarge_log.Serial = "-1";
                vou.Add(echarge_log);
            }



            echarge_log.Message = DtMsg.Rows[0][1].ToString();
            echarge_log.Code = DtMsg.Rows[0][0].ToString();

            return vou;



        }
    }
}
