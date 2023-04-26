using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MomknServices.Models;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Data;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.Classes
{
    public static class ECIntegeration

    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        static string[] PSC = new string[4];

        public static MessageInfoDetails Cancel(string requestIdInquiry, string billingAccount, int billerID, string billNumber, string ePayBillRecordID, string paymentRefInfo, string cardType, int requestId,int servId,int DenominationId)
        {


          
            MessageInfoDetails cls = new MessageInfoDetails();
            string feesAmounts_ = "";
            string paymentAmounts_ = "";
            string amount_ = "", AccountName = "", ECardmomknPaymentId = "", totalDeducts = "", baseAddress;

            var result = "";
            //int request_id = get_request_id(billingAccount, BillerID, userid);
            // int service_id = service_id;
            try
            {
                DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "get_electricity_details", int.Parse(requestIdInquiry));

                //if (myDataSet.Tables["0"].Rows.Count > 0)
                //{
                feesAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["feesAmounts"]);
                paymentAmounts_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["paymentAmounts"]);
                amount_ = Convert.ToString(myDataSet.Tables[0].Rows[0]["amount"]);
                AccountName = Convert.ToString(myDataSet.Tables[0].Rows[0]["AccountName"]);
                ECardmomknPaymentId = Convert.ToString(myDataSet.Tables[0].Rows[0]["ECardmomknPaymentId"]);
                totalDeducts = Convert.ToString(myDataSet.Tables[0].Rows[0]["totalDeducts"]);

                cls.request_id = requestId.ToString();
                if (!string.IsNullOrEmpty(amount_) && Single.Parse(amount_) > 0)
                {
                    //Integeration.Instance.DenominationID = DenominationId;
                    Integeration.Instance.GetPSC(PSC, DenominationId);

                    //PSC[0] = "http://164.160.104.66:7001/ElectricityCardsRecharge/rest/electricityCardService/";
                    //PSC[0] = "http://164.160.104.66:7001/WaterCardsRecharge/rest/service/";
                    baseAddress = PSC[0]+ "cancelPayment";
                   

                    var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));
                    http.Headers.Add(HttpRequestHeader.Authorization, "Basic " + Convert.ToBase64String(System.Text.ASCIIEncoding.ASCII.GetBytes(PSC[2] + ":" + PSC[3])));
                   
                    http.ContentType = "application/json";
                    http.Method = "POST";
                    http.Timeout = int.Parse(PSC[1]);


                    // string feesAmounts_ = ViewState["feesAmounts"].ToString();
                    // string paymentAmounts_ = ViewState["paymentAmounts"].ToString();
                    List<feesAmounts> feesAmounts = new JavaScriptSerializer().Deserialize<List<feesAmounts>>(Convert.ToString(feesAmounts_));
                    List<paymentCardAmounts> paymentAmounts = new JavaScriptSerializer().Deserialize<List<paymentCardAmounts>>(Convert.ToString(paymentAmounts_));
                  
                    using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                    {



                        string json_new = new JavaScriptSerializer().Serialize(new
                        {

                            transactionId = requestId,
                            billRecId = ePayBillRecordID,
                            cardType = cardType,
                            billingAcccount = billingAccount,


                            billerId = billerID,
                            billNumber = billNumber,

                            paymentRefInfo = paymentRefInfo,
                            momknPaymentId = requestIdInquiry,
                            feesAmounts,
                            paymentAmounts

                        });


                        streamWriter.Write(json_new);
                    }
                   
                  
                    HttpStatusCode statusCode;

                    var httpResponse = (HttpWebResponse)http.GetResponse();
                  
                    statusCode = httpResponse.StatusCode;

                    using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                    {
                        result = streamReader.ReadToEnd();

                        if (Convert.ToString(statusCode) == "OK")
                        {
                           
                            cls.StateCode = 200;
                            cls.MessageDetails = result;
                            cls.StateMessage = "sucsseed";
                            cls.request_id = requestId.ToString();
                            cls.Amount = Convert.ToString(amount_);



                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ECardmomknPaymentId='" + ECardmomknPaymentId + "',ServicesId='" + servId + "',totalDeducts='" + totalDeducts + "',billRecId='" + ePayBillRecordID + "',billNumber='" + billNumber + "',Provider_Response='" + result + "'where Id='" + requestId + "'");


                            // MessageBox.SetMessage("result" + result.ToString(), centers.Messages.MessageType.Warning);


                        }
                        else
                        {
                            cls.StateCode = -1;
                            cls.MessageDetails = result;
                            cls.StateMessage = result;
                            cls.request_id = requestId.ToString();
                            cls.Amount = Convert.ToString(amount_);

                            DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',ECardmomknPaymentId='" + ECardmomknPaymentId + "',ServicesId='" + servId + "',totalDeducts='" + totalDeducts + "',billRecId='" + ePayBillRecordID + "',billNumber='" + billNumber + "',Provider_Response='" + result + "' where Id='" + requestId + "'");


                            // result = "-1";

                        }








                    }
                }
                else
                {
                    cls.StateCode = -1;
                    cls.MessageDetails = "القيمة فارغة";
                    cls.StateMessage = "القيمة فارغة";
                    cls.request_id = requestId.ToString();

                    DB.ExecuteNonQuery(ConnectionString2, CommandType.Text, "update Electricity_log set AccountName='" + AccountName + "',amount='" + decimal.Parse(amount_) + "',Code='" + cls.StateCode + "',paymentAmounts='" + paymentAmounts_.ToString() + "',feesAmounts='" + feesAmounts_.ToString() + "',RequestIdInquiry='" + requestIdInquiry + "',totalDeducts='" + totalDeducts + "',billRecId='" + ePayBillRecordID + "',billNumber='" + billNumber + "' where Id='" + requestId + "'");


                }




            }
            catch (System.Exception ex)
            {
                // MessageBox.SetMessage(ex.Message, centers.Messages.MessageType.Warning);

                //Value_txt.Text = ex.Message;
                cls.StateCode = GetData.GetCode(ex.Message);
              
                cls.MessageDetails = ex.Message;

                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "electricity_update", cls.MessageDetails, requestId);

            }

            return cls;

        }



      
    }


}