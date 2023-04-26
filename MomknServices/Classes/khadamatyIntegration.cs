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

namespace MomknServices.Classes
{
    public class khadamatyIntegration
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        //static string UserId = GetData.return_user(10).ToString();
        //static string Pass = GetData.return_password(10).ToString();
        //static string Paramater = GetData.return_Paramater(10).ToString();
        string[] PSC = new string[4];
        DataTable dt;
        DataRow[] dr;
        int AgentCode,  AppId;

        private decimal Amount;
        public decimal amount
        {
            get { return Amount; }
            set { Amount = value; }
        }

        private decimal Fees;
        public decimal fee
        {
            get { return Fees; }
            set { Fees = value; }
        }

        private string Pin;
        public string pin
        {
            get { return Pin; }
            set { Pin = value; }
        }

        private string BillRefNumber;
        public string billRefNumber
        {
            get { return BillRefNumber; }
            set { BillRefNumber = value; }
        }


        private string AsyncRqUID;
        public string asyncRqUID
        {
            get { return AsyncRqUID; }
            set { AsyncRqUID = value; }
        }


        private string ExtraBillInfo;
        public string extraBillInfo
        {
            get { return ExtraBillInfo; }
            set { ExtraBillInfo = value; }
        }
        

        private int ServiceId;
        public int serviceId
        {
            get { return ServiceId; }
            set { ServiceId = value; }
        }

        private List<InqFields> InqFields;
        public List<InqFields> inqFields
        {
            get { return InqFields; }
            set { InqFields = value; }
        }

        private string SenderTrans;
        public string senderTrans
        {
            get { return SenderTrans; }
            set { SenderTrans = value; }
        }

        private int ServiceCount;
        public int serviceCount
        {
            get { return ServiceCount; }
            set { ServiceCount = value; }
        }


        private int DenominationId;
        public int denominationId
        {
            get { return DenominationId; }
            set { DenominationId = value; }
        }

        public void khadamatyIntegrationPay(decimal _Amount,decimal _Fees,string _Pin,string _BillRefNumber,string _AsyncRqUID,string _ExtraBillInfo,int _ServiceId,List<InqFields> _InqFields,string _SenderTrans,int _ServiceCount,int _DenominationId)
        {
            amount = _Amount;
            fee = _Fees;
            pin = _Pin;
            billRefNumber = _BillRefNumber;
            asyncRqUID = _AsyncRqUID;
            extraBillInfo = _ExtraBillInfo;
            serviceId = _ServiceId;
            inqFields = _InqFields;
            senderTrans = _SenderTrans;
            serviceCount = _ServiceCount;
            denominationId = _DenominationId;

        }

        public string Inquiry()
        {
            //Integeration.Instance.DenominationID = DenominationId;
            dt=Integeration.Instance.GetPSC(PSC,DenominationId);

            //PSC[0] = "http://164.160.104.66:7001/education/rest/service/";
            dr = dt.Select("Name= 'AgentCode'");
            AgentCode = Convert.ToInt32(dr[0][1].ToString());

            dr = dt.Select("Name= 'AppId'");
            AppId = Convert.ToInt32(dr[0][1].ToString());
            

            string result = "";

            try
            {

                var baseAddress = PSC[0]+ "Inquiry";

                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));


                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout =int.Parse( PSC[1]);



                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        ServiceId,
                        SenderTrans,
                        InqFields,
                        Auth = new Auth
                        {


                            UserId = PSC[2],
                            Password = PSC[3],
                            AgentCode = AgentCode,
                            AppId = AppId
                        }

                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    if (statusCode.ToString() == "OK")
                    {
                        return result;

                    }

                    else
                    {

                        result = "";

                    }




                }


            }

            catch (Exception e)
            {
                //Console.WriteLine(e.Message);

                // throw;
                result = e.Message;
            }

            return result;
        }

        public string Payment()
        {
            //Integeration.Instance.DenominationID = DenominationId;
            dt = Integeration.Instance.GetPSC(PSC,DenominationId);

            dr = dt.Select("Name= 'AgentCode'");
            AgentCode = Convert.ToInt32( dr[0][1].ToString());
           
            dr = dt.Select("Name= 'AppId'");
            AppId = Convert.ToInt32(dr[0][1].ToString());

            //string[] words = Paramater.Split(',');
            //int AgentCode = int.Parse(words[0]);
            //int AppId = int.Parse(words[1]);
            List<InqFields> Fields = inqFields;

            string result = "";

            try
            {

                var baseAddress = PSC[0] + "Payment";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));


                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout =int.Parse( PSC[1]);




                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                        ServiceId,
                        SenderTrans,
                        ServiceCount,
                        Amount,
                        Fees,
                        Pin,
                        BillRefNumber,
                        AsyncRqUID,
                        ExtraBillInfo,
                        Fields,
                        Auth = new Auth
                        {


                            UserId = PSC[2],
                            Password = PSC[3],
                            AgentCode = AgentCode,
                            AppId = AppId
                        }

                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    if (statusCode.ToString() == "OK")
                    {
                        return result;

                    }

                    else
                    {

                        result = "";

                    }




                }


            }

            catch (Exception e)
            {
                //Console.WriteLine(e.Message);

                // throw;
                result = e.Message;
            }

            return result;
        }

        public string CheckStatus()
        {
            //Integeration.Instance.DenominationID = DenominationId;
            dt = Integeration.Instance.GetPSC(PSC,DenominationId);

            //dr = dt.Select("Name= 'AgentCode'");
            //AgentCode = Convert.ToInt32(dr[0][1].ToString());

            //dr = dt.Select("Name= 'AppId'");
            //AppId = Convert.ToInt32(dr[0][1].ToString());

            //string[] words = Paramater.Split(',');
            //int AgentCode = int.Parse(words[0]);
            //int AppId = int.Parse(words[1]);
            List<InqFields> Fields = inqFields;

            string result = "";

            try
            {
                PSC[0] = "https://gateway.khadamaty.com.eg/V3/api/";
                var baseAddress = PSC[0] + "CheckStatus";
                var http = (HttpWebRequest)WebRequest.Create(new Uri(baseAddress));


                http.ContentType = "application/json";
                http.Method = "POST";
                http.Timeout = int.Parse(PSC[1]);




                using (var streamWriter = new StreamWriter(http.GetRequestStream()))
                {
                    string json = new JavaScriptSerializer().Serialize(new
                    {
                      
                        SenderTrans,
                       
                        Auth = new Auth
                        {


                            UserId = PSC[2],
                            Password = PSC[3],
                            AgentCode = 8364,
                            AppId = 27
                        }

                    });

                    streamWriter.Write(json);
                }

                HttpStatusCode statusCode;


                var httpResponse = (HttpWebResponse)http.GetResponse();
                statusCode = httpResponse.StatusCode;
                using (var streamReader = new StreamReader(httpResponse.GetResponseStream()))
                {
                    result = streamReader.ReadToEnd();
                    if (statusCode.ToString() == "OK")
                    {
                        return result;

                    }

                    else
                    {

                        result = "";

                    }




                }


            }

            catch (Exception e)
            {
                //Console.WriteLine(e.Message);

                // throw;
                result = e.Message;
            }

            return result;
        }

        public override string ToString()
        {
            try
            {
                return "Amount=" + Amount + " & Fees=" + Fees + " & Pin=" + Pin + " & BillRefNumber=" + BillRefNumber + " & AsyncRqUID=" + AsyncRqUID + " & ExtraBillInfo=" + ExtraBillInfo + " & ServiceId=" + ServiceId + " & SenderTrans=" + SenderTrans + " & ServiceCount=" + ServiceCount + " & [InqFields] : " + ConvertList(InqFields);
            }
            catch
            {
                return "";
            }
        
        }
        private  string ConvertList(List<InqFields> _InqFields)
        {
            int i = 0;
            string statment = "";
            try
            {
                foreach (InqFields Inq in _InqFields)
                {
                    statment += "SFId=" + Inq.SFId + " &Label=" + Inq.Label + " &Value=" + Inq.Value;
                    i++;
                    if (i < _InqFields.Count)
                        statment += "\n";

                }
            }
            catch (Exception exp)
            {
                statment = exp.Message;
            }
            return statment;
        }

        ~khadamatyIntegration()
        {
           
        }
    }
}