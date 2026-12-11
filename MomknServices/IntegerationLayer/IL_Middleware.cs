using MomknServices.Classes;
using MomknServices.Classes.DAO;
using MomknServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.IntegerationLayer
{
    class SwitchToken
    {
        public string password { get; set; }
        public string username { get; set; }
    }
    public static class IL_Middleware
    {

        public static void InsertTransactionLogMagic(RequestResponseLog requestResponseLog)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("InsertTransactionLogMagic", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Id", requestResponseLog.Id);
                        cmd.Parameters.AddWithValue("@RequestType", requestResponseLog.RequestType);
                        cmd.Parameters.AddWithValue("@RequestTypeName", requestResponseLog.RequestTypeName);
                        cmd.Parameters.AddWithValue("@ServiceID", requestResponseLog.ServiceID);
                        cmd.Parameters.AddWithValue("@Mobile", requestResponseLog.Mobile);
                        cmd.Parameters.AddWithValue("@TransactionID", requestResponseLog.TransactionID);
                        cmd.Parameters.AddWithValue("@Request", requestResponseLog.Request);
                        cmd.Parameters.AddWithValue("@Response", requestResponseLog.Response);
                        cmd.Parameters.AddWithValue("@Amount", requestResponseLog.Amount);
                        cmd.Parameters.AddWithValue("@Status", requestResponseLog.Status);
                        cmd.Parameters.AddWithValue("@RequestID", requestResponseLog.RequestID);
                        cmd.Parameters.AddWithValue("@ErrorCode", requestResponseLog.ErrorCode);
                        cmd.Parameters.AddWithValue("@IsInsert", 1);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

            }
            catch (System.Exception ex)
            {
                throw;
            }
        }

        public static decimal MagicCustomServiceFees(string code, decimal amount)
        {
            string serviceFeesFilePath = ConfigurationManager.AppSettings["ServiceFeesFilePath"];
            var result = File.ReadAllText(serviceFeesFilePath);
            List<ServiceFees> feesList = JsonConvert.DeserializeObject<List<ServiceFees>>(result);
            var serviceFeesList = feesList.Where(x => x.Code == code).FirstOrDefault();
            foreach (var range in serviceFeesList.Fees)
            {
                if (amount >= range.From && amount < range.To)
                {
                    return range.Charge;
                }
            }
            return serviceFeesList.DefaultFees; // Or throw an exception if the number doesn't fall within any range.
        }
        public static string Connect(object obj, string[] PSC, string BaseAddress, string TokenType)
        {

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;


                var http = (HttpWebRequest)WebRequest.Create(new Uri(PSC[0] + BaseAddress));
                if (TokenType.Contains("Bearer"))
                    http.Headers.Add(HttpRequestHeader.Authorization, TokenType + (PSC[3]));
                else
                    http.Headers.Add(HttpRequestHeader.Authorization, TokenType + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                http.ContentType = "application/json";
                http.Method = "Post";
                http.Timeout = int.Parse(PSC[1]);



                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(obj);

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;



                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    return streamReader.ReadToEnd();

                }

            }
            catch (WebException ex)
            {
                string Message = "";
                using (WebResponse response = ex.Response)
                {
                    if (response != null)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                            Message = streamReader.ReadToEnd();
                        //int x = (int)httpResponse.StatusCode;
                        //if (Validates.CheckJSON(Message))
                        //{

                        //    JObject o = JObject.Parse(Message);



                        //}
                        //else
                        //{
                        //    return Message;
                        //}
                    }
                    else
                    {

                        Message = ex.Message;
                    }
                }
                return Message;
            }

        }

        public static string Connect(string[] PSC, string BaseAddress)
        {

            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;


                var http = (HttpWebRequest)WebRequest.Create(new Uri(BaseAddress));
                //http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes("momknEfinanceUniversityAdmin:momknEfinanceUniversityAdminPass")));

                http.ContentType = "application/json";
                http.Method = "GET";
                http.Timeout = int.Parse(PSC[1]);




                HttpStatusCode statusCode;

                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    return streamReader.ReadToEnd();

                }



            }
            catch (System.Exception ex)
            {
                return ex.Message;
            }

        }


        public static ProviderResponse ConnectSwitch(object obj, string[] PSC, string BaseAddress, string TokenType)
        {
            ProviderResponse PR = new ProviderResponse();
            try
            {
                //Integeration.Instance.DenominationID = DenominationId;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;


                var http = (HttpWebRequest)WebRequest.Create(new Uri(PSC[0] + BaseAddress));
                if (TokenType.Contains("Bearer"))
                    http.Headers.Add(HttpRequestHeader.Authorization, TokenType + (PSC[3]));
                else
                    http.Headers.Add(HttpRequestHeader.Authorization, TokenType + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                http.ContentType = "application/json";
                http.Method = "Post";
                http.Timeout = int.Parse(PSC[1]);


                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(obj);

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                if (statusCode == HttpStatusCode.OK)
                {




                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        PR.Code = 200;
                        PR.StatusCode = 200;
                        PR.Message = streamReader.ReadToEnd();

                    }
                }
                else
                {
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {

                        if (!String.IsNullOrEmpty(httpResponse.StatusCode.ToString()))
                            PR.StatusCode = (int)httpResponse.StatusCode;

                        if (PR.StatusCode == 202)
                            PR.Code = -200;

                        else
                        {
                            PR.Code = int.Parse(statusCode.ToString());
                            PR.StatusCode = (int)httpResponse.StatusCode;

                        }

                        PR.Message = streamReader.ReadToEnd();

                    }
                }

            }
            catch (WebException e)
            {

                string Message = "";
                //PR.Message=((HttpWebResponse)e.Response).StatusDescription;
                using (WebResponse response = e.Response)
                {
                    if (response != null)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                            Message = streamReader.ReadToEnd();
                        int x = (int)httpResponse.StatusCode;
                        if (Validates.CheckJSON(Message))
                        {

                            JObject o = JObject.Parse(Message);

                            if ((o["responseCode"] != null))
                                PR.Code = int.Parse(o["responseCode"].ToString());
                            else
                                PR.Code = -300;

                            if (!String.IsNullOrEmpty(httpResponse.StatusCode.ToString()))
                                PR.StatusCode = (int)httpResponse.StatusCode;
                            else
                                PR.StatusCode = 0;

                            PR.Message = Message;
                        }
                        else
                        {
                            PR.Code = -300;
                            PR.StatusCode = 0;
                            PR.Message = Message;
                        }
                    }
                    else
                    {

                        if (e.Status == WebExceptionStatus.Timeout)
                        {
                            PR.Code = -200;
                            PR.StatusCode = (int)WebExceptionStatus.Timeout;
                        }
                        else if (e.Status == WebExceptionStatus.ConnectFailure)
                        {
                            PR.Code = -300;
                            PR.StatusCode = (int)WebExceptionStatus.ConnectFailure;
                        }
                        else if (e.Status == WebExceptionStatus.ReceiveFailure)
                        {
                            PR.Code = -300;
                            PR.StatusCode = (int)WebExceptionStatus.ReceiveFailure;
                        }
                        else
                        {

                            PR.Code = -200;
                            PR.StatusCode = (int)(WebExceptionStatus)e.Status;
                        }
                        PR.Message = e.Message;
                    }
                }
            }
            catch (System.Exception ex)
            {
                // Get stack trace for the exception with source file information
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();

                PR.Code = -200;
                PR.Message = "Line : " + line + "-" + ex.StackTrace + "-" + ex.Message;
            }
            return PR;
        }

        public static TopUpResponse ConnectOrangeSwitch(string switchURL, int DenominationId, TopupRequest topupRequest)
        {
            int insertdId = 0;
            TopUpResponse topUpResponse = new TopUpResponse();
            try
            {

                //PSC[0] = "http://164.160.104.66:7001/Topup/";
                string baseAddress = @"http://45.240.88.121:8900/api/TransactionPaymentRequest/TransactionRequest";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));

                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = 60000;

                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(topupRequest).ToString();
                    streamWriter.Write(json);

                    insertdId = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", null,
                    ((int)RequestType.Bill), "IL_Middleware", topupRequest?.serviceId.ToString(), topupRequest.parameterInput, null, json, null, decimal.Parse(topupRequest.amount.ToString()), null, null, null, 1).ToString());
                }

                HttpStatusCode statusCode;
                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;

                if (statusCode == HttpStatusCode.OK)
                {
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        topUpResponse = new JavaScriptSerializer().Deserialize<TopUpResponse>(streamReader.ReadToEnd());
                        topUpResponse.Code = 200;
                        topUpResponse.StatusCode = 200;
                        topUpResponse.Message = streamReader.ReadToEnd();

                        var isupdated = Convert.ToInt32(DB.ExecuteScalar(ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertTransactionLogMagic", insertdId,
                    null, null, null, null, null, null, streamReader.ReadToEnd(), null, null, null, null, 0).ToString());
                    }
                }
                else
                {
                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {

                        if (!String.IsNullOrEmpty(httpResponse.StatusCode.ToString()))
                            topUpResponse.StatusCode = (int)httpResponse.StatusCode;

                        if (topUpResponse.StatusCode == 202)
                            topUpResponse.Code = -200;

                        else
                        {
                            topUpResponse.Code = int.Parse(statusCode.ToString());
                            topUpResponse.StatusCode = (int)httpResponse.StatusCode;
                        }

                        topUpResponse.Message = streamReader.ReadToEnd();
                    }
                }
            }
            catch (WebException e)
            {

                string Message = "";
                //PR.Message=((HttpWebResponse)e.Response).StatusDescription;
                using (WebResponse response = e.Response)
                {
                    if (response != null)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        using (var streamReader = new StreamReader(response.GetResponseStream()))
                            Message = streamReader.ReadToEnd();
                        int x = (int)httpResponse.StatusCode;
                        if (Validates.CheckJSON(Message))
                        {

                            JObject o = JObject.Parse(Message);

                            if (topUpResponse.Code == null)
                                topUpResponse.Code = -300;

                            if (!String.IsNullOrEmpty(httpResponse.StatusCode.ToString()))
                                topUpResponse.StatusCode = (int)httpResponse.StatusCode;
                            else
                                topUpResponse.StatusCode = 0;

                            topUpResponse.Message = Message;
                        }
                        else
                        {
                            topUpResponse.Code = -300;
                            topUpResponse.StatusCode = 0;
                            topUpResponse.Message = Message;
                        }
                    }
                    else
                    {

                        if (e.Status == WebExceptionStatus.Timeout)
                        {
                            topUpResponse.Code = -200;
                            topUpResponse.StatusCode = (int)WebExceptionStatus.Timeout;
                        }
                        else if (e.Status == WebExceptionStatus.ConnectFailure)
                        {
                            topUpResponse.Code = -300;
                            topUpResponse.StatusCode = (int)WebExceptionStatus.ConnectFailure;
                        }
                        else if (e.Status == WebExceptionStatus.ReceiveFailure)
                        {
                            topUpResponse.Code = -300;
                            topUpResponse.StatusCode = (int)WebExceptionStatus.ReceiveFailure;
                        }
                        else
                        {

                            topUpResponse.Code = -200;
                            topUpResponse.StatusCode = (int)(WebExceptionStatus)e.Status;
                        }
                        topUpResponse.Message = e.Message;
                    }
                }
            }
            catch (System.Exception ex)
            {
                // Get stack trace for the exception with source file information
                var st = new StackTrace(ex, true);
                // Get the top stack frame
                var frame = st.GetFrame(0);
                // Get the line number from the stack frame
                var line = frame.GetFileLineNumber();

                topUpResponse.Code = -200;
                topUpResponse.Message = "Line : " + line + "-" + ex.StackTrace + "-" + ex.Message;
            }
            return topUpResponse;
        }

        public static string GetToken(int ServiceID)
        {
            string token = "";
            //Connect Switch
            try
            {
                string[] PSC = new string[4];
                Integeration.Instance.GetPSC(PSC, ServiceID);


                SwitchToken ST = new SwitchToken();
                ST.password = PSC[3];
                ST.username = PSC[2];


                //PSC[0] = "http://164.160.104.136:8087/momknswitch/api/v1.0/";
                string Response = IL_Middleware.Connect(ST, PSC, "login", "Basic ");
                if (Validates.CheckJSON(Response))
                {
                    JObject o = JObject.Parse(Response);
                    if (o["responseCode"].ToString() == "200")
                    {

                        string data = o["data"].ToString();
                        JObject oToken = JObject.Parse(data);
                        token = oToken["token"].ToString();
                    }
                }
            }
            catch (Exception exp)
            {
                token = exp.Message;
            }
            return token;
        }
    }
}