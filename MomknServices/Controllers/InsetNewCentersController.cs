using System;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using MomknEncryption;
using System.Web;
using MomknServices.DBLayer;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace MomknServices.Controllers
{
    public class InsetNewCentersController : ApiController
    {
        int ServId = 164;

        DataTable DtMsg;
        Centers gserv = new Centers();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        int UserId = 0;
        // GET: InsetNewCenters
        [HttpGet]
        public async Task Index()
        {
            DataSet ds;

            ds = DB.ExecuteDataset(ConnectionString2, CommandType.Text, "select * from NewCenters");
            await Task.Run(() =>
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {

                    AddCenter(int.Parse(ds.Tables[0].Rows[i]["CenterID"].ToString()),
                        ds.Tables[0].Rows[i]["CenterName"].ToString(),
                        ds.Tables[0].Rows[i]["Branch"].ToString(),
                        ds.Tables[0].Rows[i]["Branch"].ToString(),
                        "",
                        "", ds.Tables[0].Rows[i]["Mobile_No"].ToString(), ds.Tables[0].Rows[i]["Mobile_No"].ToString(), ds.Tables[0].Rows[i]["RepName"].ToString(), ds.Tables[0].Rows[i]["Name"].ToString(), "", "", "", "", ds.Tables[0].Rows[i]["CenterName"].ToString(), "", ds.Tables[0].Rows[i]["DealWay"].ToString(), ds.Tables[0].Rows[i]["RepID"].ToString());

                }
            });
        }
        private async Task AddCenter(int CenterID, string edCenterName, string govern, string region, string edAddress, string edPhone, string edMobile, string Mobile2, string sales_person, string edOwnerName, string edEmail, string edtComm, string edtTax, string national_id, string activity, string sim_no, string Deal_way, string RepID, string ChannelId = "", string Language = "ar")
        {
            //UserData LoginedUser = new Models.UserData();
            //LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            //UserId = Convert.ToInt32(LoginedUser.UserId);

            try
            {
                string password = "";
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, 33);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.InActiveService, 0, Language);

                }
                else
                {

                    bool error = false;





                    if (Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CentersValidation", edMobile, 1, -1)) > 0)
                    {

                        error = true;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MobileAlreadyExist, 0, Language);
                        gserv.Status = "Fail";
                    }
                    else if (!string.IsNullOrEmpty(Mobile2) && Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CentersValidation", Mobile2, 1, -1)) > 0)
                    {
                        error = true;
                        DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.MobileAlreadyExist, 0, Language);
                        gserv.Status = "Fail";
                    }
                    if (error == false)
                    {
                        password = GetData.GenerateRandomNumeric(6).ToString();
                        int centerTempId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "AddNewAccountTemp"
                          , CenterID
                         , edCenterName
                         , Hash.Encrypt(password)
                         , edOwnerName
                         , edAddress
                         , edMobile
                         , edPhone
                         , 0.0
                         , edEmail
                         , edtComm
                         , edtTax
                         , "B", false, 49,
                         region, sales_person,
                           49, RepID, national_id, activity, sim_no, Deal_way, govern, Mobile2));

                        if (centerTempId > 0)
                        {


                            int newbalance = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "AddNewAccountApproveTemp",
                                        centerTempId
                                       , edCenterName
                                               , edOwnerName
                                               , edAddress
                                               , edMobile
                                               , edPhone
                                               , 0.0
                                               , edEmail
                                               , edtComm
                                               , edtTax
                                               , "B", false, RepID,
                                               region, sales_person, national_id, activity, sim_no, Deal_way, govern, Mobile2, Hash.Encrypt(password)).ToString());


                            DataSet ds = DB.ExecuteDataset(ConnectionString2, "send_password", int.Parse(newbalance.ToString()));
                            string user_name = ds.Tables[0].Rows[0]["user_name"].ToString();
                            // password = ds.Tables[0].Rows[0]["password"].ToString();
                            string mobile_num = ds.Tables[0].Rows[0]["mobile_num"].ToString();
                            string center_id = ds.Tables[0].Rows[0]["center_id"].ToString();
                             victorysms.getMessage(get_invoice_message(user_name, password, center_id).ToString(), "A", mobile_num);
                            //DataSet ds = DB.ExecuteDataset(ConnectionString2, "send_password", int.Parse(newbalance.ToString()));
                            //string user_name = ds.Tables[0].Rows[0]["user_name"].ToString();

                            //string mobile_num = ds.Tables[0].Rows[0]["mobile_num"].ToString();
                            //string center_id = ds.Tables[0].Rows[0]["center_id"].ToString();

                            //victorysms.getMessage(get_invoice_message(user_name, password, center_id).ToString(), "A", mobile_num);

                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                            gserv.Status = "successed";


                        }
                        else if (centerTempId == -1)
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.DupplicatedRequest, 0, Language);
                            gserv.Status = "successed";
                        }
                        else
                        {
                            DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.AccountCreationUnderProcess, 0, Language);
                            gserv.Status = "successed";
                        }
                    }





                }
            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);

                gserv.Status = "Fail";
            }


            gserv.Message = DtMsg.Rows[0][1].ToString();
            gserv.Code = (DtMsg.Rows[0][0].ToString());
        }
        private string get_invoice_message(string name, string pass, string center_id)
        {
            string msg = "اسم المستخدم  :" + name + "وكلمة المرور :" + pass + " ورقم المركز: " + center_id;

            return msg;

        }

    }
}