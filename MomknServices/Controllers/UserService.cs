using System;
using System.Web;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data.SqlClient;
using MomknServices.Models;
using System.Data;
using MomknServices.Classes;




namespace MomknServices.Controllers
{
    public class UserServiceController : ApiController
    {

        Centers C = new Centers();
        string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        int ServId = 6,UserId=0;
      

        [HttpPost]
        [Tokenization]
        public Centers AddCenter([FromBody] UserRequest model)
        {
            try
            {

                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetServicesForm", ServId, 0);

                if (!Convert.ToBoolean(myDataSet.Tables[0].Rows[0]["Active"]))
                {
                    C.Message = " الخدمة غير مفعلة الأن من فضلك جرب في وقت لاحق !";
                    C.Code = "-203";
                    C.Status = "Fail";

                }
                else
                {

                    bool error = false;




                    if (Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "CentersValidation", model.Mobile, 1, -1)) > 0)
                    {

                        error = true;
                        C.Message = "تليفون محمول مستخدم من قبل،برجاء كتابه رقم اخر";
                        C.Code = "-202";
                        C.Status = "0";
                    }

                    if (error == false)
                    {



                        int CenterTempId = Convert.ToInt32(DB.ExecuteScalar(ConnectionString2, "Add_local_Center", model.CenterName, model.CenterName, model.Address, model.Mobile, model.SSN, model.City));

                        if (CenterTempId > 0)
                        {
                            

                            C.Message = "من فضلك قم باعاده كتابه رمز التفعيل الذي سوف يصلك في رساله";
                            C.Code = "200";
                            C.Status = CenterTempId.ToString();


                        }
                        else
                        {
                            C.Message = "حدث خطأ ،،،رجاء المحاوله في وقت لاجق !";
                            C.Code = "-201";
                            C.Status = "Fail";
                        }
                    }





                }
            }
            catch (System.Exception ex)
            {
                C.Message = ex.Message;
                C.Code = "-204";
                C.Status = "Fail";
            }

            return C;

        }


        [HttpPost]
        [Tokenization]
        public Centers ConfirmSMS([FromBody] UserRequestSMS model)
        {
            int error = 0;
            string request = model.UserName + "-" + model.Password + "-" + model.CenterID + "-" + model.Id + "-" + model.OTP;
            try
            {
                
            
                int count = 0;
                error = 1;
               
              
                if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                {
                    error = 2;
                    count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ValidateCenterOTPById", model.Id, model.OTP,1).ToString());

                    if (count > 0)
                    {
                       
                        C.Message = "تمت العمليه بنجاح";
                        C.Code = "200";
                        C.Status = "Success";
                    }
                    else if (count == -1)
                    {
                        C.Message = "لقد تجاوز الوقت الحد المسموح به";
                        C.Code = "-207";
                        C.Status = "Fail";
                    }
                    else
                    {
                        C.Message = "خطأ في رقم المصادقة";
                        C.Code = "-208";
                        C.Status = "Fail";
                    }

                }
                else
                {
                    C.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    C.Code = "-1";
                    C.Status = "Fail";
                }
            }
            catch(Exception ex)
            {
                C.Message = ex.Message + " Error : " + error + "-"+request;
                C.Code = "-204";
                C.Status = "Fail";
                int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.CenterID,
                                                       "", request, "ConfirmSMS"));
            }

            return C;

        }


        [HttpPost]
        [Tokenization]
        public Centers ResendSMS([FromBody] UserRequestSMS model)
        {
            try
            {
               
                int count = 0;
                //SqlDataReader DR = DB.ExecuteReader(ConnectionString2, "ValidateUser_withreqip", model.UserName, model.Password, int.Parse(model.CenterID), HttpContext.Current.Request.UserHostAddress);

                //bool Valid = DR.Read();
                if (Validates.Authenticate(model.UserName, model.Password, model.CenterID, out UserId))
                {
                   

                    if (model.OTP == "0")
                    {
                        string otp = GetData.GenerateRandomNumeric(6);//"123456";// 
                        count = int.Parse(DB.ExecuteScalar(ConnectionString2, "ValidateCenterOTPById", model.Id,otp,2).ToString());
                        if (count == 1)
                        {
                           
                            string mobile_no = (DB.ExecuteScalar(ConnectionString2, "GetUserMobile",UserId).ToString());
                            victorysms.getMessage("Magic OTP: " + otp, "A", mobile_no);
                            C.Message = "تمت العمليه بنجاح";
                            C.Code = "200";
                            C.Status = "Success";

                            int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", model.CenterID,
                                                      "API", otp, "SMS"));
                        }
                        else
                        {
                            C.Message = "لقد تجاوز عدد الرسايل المسموح به";
                            C.Code = "-207";
                            C.Status = "Fail";
                        }
                    }
                    else
                    {
                        C.Message = "خطأ في البيانات المرسلة!";
                        C.Code = "-1";
                        C.Status = "Fail";
                    }
                   

                }
                else
                {
                    C.Message = "بيانات غير صحيحة لدي الشركة قم بمراجعة موفر الخدمة!";
                    C.Code = "-1";
                    C.Status = "Fail";
                }
            }
            catch (Exception ex)
            {
                C.Message = ex.Message;
                C.Code = "-204";
                C.Status = "Fail";
            }

            return C;

        }
    }
}
