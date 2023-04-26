using MomknServices.IntegerationLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
namespace MomknServices.Classes.ProviderSMS
{
    public class ProviderSMS
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        public string accountId { get; set; }
        public string password { get; set; }
        public string secretkey { get; set; }
        public string senderName { get; set; }
        public string SMSText { get; set; }
        public string receiverMSISDN { get; set; }
        public string providerID { get; set; }


        public static void Send(string SMSText,string ReceiverMSISDN)
        {
            ProviderSMS PSMS = new ProviderSMS();
            string[] PSC = new string[4];
            DataRow[] dr;
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetProviderSMS");
            if (myDataSet.Tables.Count > 0)
            {
                if (myDataSet.Tables[0].Rows.Count > 0)
                {
                    PSC[0] = myDataSet.Tables[0].Rows[0][1].ToString();
                    PSC[1] = myDataSet.Tables[0].Rows[0][2].ToString();
                    PSMS.accountId= myDataSet.Tables[0].Rows[0][3].ToString();
                    PSMS.password = myDataSet.Tables[0].Rows[0][4].ToString();

                    dr = myDataSet.Tables[1].Select("Name= 'secretkey'");
                    PSMS.secretkey =(dr[0][1].ToString());

                    PSMS.senderName= myDataSet.Tables[0].Rows[0][5].ToString();
                    PSMS.SMSText = SMSText;
                    PSMS.receiverMSISDN = ReceiverMSISDN;
                    PSMS.providerID = myDataSet.Tables[0].Rows[0][6].ToString();

                    string Response = IL_Middleware.Connect(PSMS, PSC, "", "Basic ");
                }
            }
        }
        //public DataTable GetPSC(string[] PSC, int DenominationID)
        //{
        //    DataTable dt = new DataTable();
            
        //    if (myDataSet.Tables.Count > 0)
        //    {
        //        if (myDataSet.Tables[0].Rows.Count > 0)
        //        {
        //            //URL
        //            PSC[0] = myDataSet.Tables[0].Rows[0][0].ToString();
        //            //TimeOut
        //            PSC[1] = myDataSet.Tables[0].Rows[0][1].ToString();
        //            //UserName
        //            PSC[2] = myDataSet.Tables[0].Rows[0][2].ToString();
        //            //UserPassword
        //            PSC[3] = myDataSet.Tables[0].Rows[0][3].ToString();
        //        }
        //        if (myDataSet.Tables[1].Rows.Count > 0)
        //            dt = myDataSet.Tables[1];

        //    }

        //    return dt;
        //}
    }
}