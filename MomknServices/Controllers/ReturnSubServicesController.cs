
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;
using System.Web;
using System;
using MomknServices.DBLayer;
using System.Collections.Generic;

namespace MomknServices.Controllers
{
    public class ReturnSubServicesController : ApiController
    {


        int UserId = 0;
        DataTable DtMsg;
        [HttpGet]
        [Tokenization]
        public SubServiceList Get(/*string UserName, string Password, string CenterID,*/ int ServiceId, int SubServiceId, string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            SubServiceList SubServList = new SubServiceList();


            try
            {

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "SelectSubServices", ServiceId, SubServiceId);



                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        SubService s = new SubService();


                        s.ServiceId = ds.Tables[0].Rows[i][0].ToString();
                        s.ServiceName = ds.Tables[0].Rows[i][1].ToString();
                        s.Price = double.Parse(ds.Tables[0].Rows[i][2].ToString());
                        s.Count = int.Parse(ds.Tables[0].Rows[i][3].ToString());

                        SubServList.Services.Add(s);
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
                //    SubServList.Message = "بياناتك غير صحيحة من فضلك جرب بياناتك بشكل صحيح";
                //    SubServList.Code = "-1";

                //}

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            SubServList.Message = DtMsg.Rows[0][1].ToString();
            SubServList.Code = DtMsg.Rows[0][0].ToString();
            return SubServList;

        }
        [HttpGet]
        [Tokenization]
        [Route("api/governorateservices/categories")]
        public GovernorateCategory governorateservices(string Language = "ar")
        {
            UserData LoginedUser = new Models.UserData();
            LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);
            UserId = Convert.ToInt32(LoginedUser.UserId);
            string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;


            GovernorateCategory GC = new GovernorateCategory();
            GovernorateServices GS;

            try
            {

                //if (Validates.Authenticate(UserName, Password, CenterID, out UserId))
                //{


                DataSet ds;

                ds = DB.ExecuteDataset(ConnectionString2, "GetGovernorateServices");



                if (ds.Tables.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        GS = GC.GovernorateServices.Find(g => g.ID == int.Parse(ds.Tables[0].Rows[i][0].ToString()));
                        if (GS == null)
                        {
                            GS = new GovernorateServices();
                            GS.ID = int.Parse(ds.Tables[0].Rows[i][0].ToString());
                            GS.CategoryName = ds.Tables[0].Rows[i][2].ToString();
                            GS.Service.Add(new ServiceList
                            {
                                BillerID = ds.Tables[0].Rows[i][1].ToString(),
                                ServiceName = ds.Tables[0].Rows[i][3].ToString(),
                                CategoryID = ds.Tables[0].Rows[i][0].ToString()
                            });

                            GC.GovernorateServices.Add(GS);
                        }
                        else
                        {
                            GS.Service.Add(new ServiceList
                            {
                                BillerID = ds.Tables[0].Rows[i][1].ToString(),
                                ServiceName = ds.Tables[0].Rows[i][3].ToString(),
                                CategoryID = ds.Tables[0].Rows[i][0].ToString()

                            });
                        }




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
                //    SubServList.Message = "بياناتك غير صحيحة من فضلك جرب بياناتك بشكل صحيح";
                //    SubServList.Code = "-1";

                //}

            }
            catch (System.Exception ex)
            {
                DtMsg = DB_MessageMapping.GetMessage((int)DB_MessageMapping.MomknMessage.GeneralError, 0, Language);
            }
            GC.Message = DtMsg.Rows[0][1].ToString();
            GC.Code = DtMsg.Rows[0][0].ToString();
            return GC;

        }

    }
}
