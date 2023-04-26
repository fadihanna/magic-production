using System;
using System.Web.Http;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using MomknServices.DBLayer;

namespace MomknServices.Controllers
{
    public class OperationsReportController : ApiController
    {

        DataTable DtMsg;
        int UserId = 0;
        [HttpGet]
        [Tokenization]
        public OperationsList Get(/*String UserName, string Password, string CenId,*/ string from_date, string to_date, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            OperationsList balList = new OperationsList();


            DataTable dt = new DataTable();
            SqlConnection conn = new SqlConnection
            (System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnectionReplca"].ConnectionString);

            try
            {


                //if (Validates.Authenticate(UserName, Password, CenId, out UserId))
                //{

                //  string sql = "select CatID,CatName,Description from MainCat order by CatID ";
                SqlCommand cmd = new SqlCommand("GetBalanceReport_actions_2", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@from", from_date);
                cmd.Parameters.AddWithValue("@to", to_date);
                cmd.Parameters.AddWithValue("@CenId", LoginedUser.AccountID);
                SqlDataAdapter adapt = new SqlDataAdapter(cmd);
                adapt.Fill(dt);
                if (dt.Rows.Count > 0)
                {

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Operations obj_Service = new Operations();
                        obj_Service.Id = dt.Rows[i]["Id"].ToString();

                        obj_Service.Amount_value = dt.Rows[i]["amount_value"].ToString();
                        obj_Service.Action_name = dt.Rows[i]["action_name"].ToString();

                        balList.Operations.Add(obj_Service);
                    }

                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.Sucess, 0, Language);
                }

                else
                {
                    DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.NoDataFounded, 0, Language);
                }

                //}
                //else
                //{
                //    balList.Message = " بيانات غير صحيحة لدي شركة ممكن قم بمراجعة الشركة !";
                //    balList.Code = "-203";


                //    Operations obj_Service = new Operations();
                //    obj_Service.Action_name = "غير مسموح لك بالاطلاع علي التقرير";
                //    balList.Operations.Add(obj_Service);
                //}
            }

            finally
            {
                conn.Close();
                conn.Dispose();
            }
            balList.Message = DtMsg.Rows[0][1].ToString();
            balList.Code = DtMsg.Rows[0][0].ToString();
            return balList;
        }


    }
}
