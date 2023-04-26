using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Web.Http;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;
using System.Text;
using System.IO;
using System.Xml;
using MomknServices.Classes;
using System.Web.Script.Serialization;


namespace MomknServices.Controllers
{
    public class CallbackhandlerController : ApiController
    {
       
        [HttpPost]
        [HttpGet]
        public HttpResponseMessage Callbackhandler(HttpRequestMessage request)
        {
           
           
            var doc = new XmlDocument();
            doc.Load(request.Content.ReadAsStreamAsync().Result);
            

            StringWriter sw = new StringWriter();
            XmlTextWriter xw = new XmlTextWriter(sw);
            doc.WriteTo(xw);
            String XmlString = sw.ToString();
            String newXmlString = XmlString.Replace("NS1:", "");
            newXmlString = newXmlString.Replace("NS2:", "");

            Envelope obj = (Envelope)XmlSerializerHelper.ObjectToXML(newXmlString, typeof(Envelope));

            Body b = obj.Body;
            CallBackHandlerRq C = b.CallBackHandlerRq;
            RequestHeader RH =C.RequestHeader;
            RequestBody R = C.RequestBody;
            Transaction T = R.Transaction;
            CharacteristicValueList CVList = RH.CharacteristicValueList;
            List<CharacteristicValue> Cv = CVList.CharacteristicValue;

            Response Rs = new Response();
            Rs.RequestId = RH.RequestId;
            Rs.Transaction = T.TransactionId;
            Rs.ResultType = Cv[0].Value.ToString();
            Rs.ResultCode = Cv[1].Value.ToString();
            Rs.ResultDesc = Cv[2].Value.ToString();

           

            var json = new JavaScriptSerializer().Serialize(Rs);

            //Write Here Stored Procedure
            //[updateTEData_Callback]
            try
            {
                DB.ExecuteNonQuery(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "updateTEData_Callback", json, Rs.RequestId);
            }
            catch (Exception exp)
            {
                  int status_action = Convert.ToInt32(DB.ExecuteScalar(System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString, "InsertLogIssue", 0,
                                                         XmlString, exp.Message, "CallBack"));
            }




          

            //CallBackHandlerRs R = new CallBackHandlerRs();

            string ResXml = "	<NS1:Envelope xmlns:NS1=\"http://schemas.xmlsoap.org/soap/envelope/\"> <NS1:Body>"
                      +"<NS1:CallBackHandlerRs xmlns:NS1=\"http://www.te.eg/esb/messages/callbackhandler\"" + ">"
                      + "<NS1:ResponseHeader><orginalReturnCode>119999</orginalReturnCode><ReturnCode>0</ReturnCode></NS1:ResponseHeader></NS1:CallBackHandlerRs>"
                      +	"</NS1:Body></NS1:Envelope>";
         
            return new HttpResponseMessage()
            {
                Content = new StringContent(ResXml, Encoding.UTF8, "application/xml")
            };
          
        }
     
    

    }
}
