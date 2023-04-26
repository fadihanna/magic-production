using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.Classes
{
    public sealed class Integeration
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;

        private Integeration()
        {
        }
        private static Integeration instance = null;
        public static Integeration Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Integeration();
                }
                return new Integeration();
            }
        }
        //public int DenominationID { get; set; }

        public DataTable GetPSC(string[] PSC,int DenominationID)
        {
            DataTable dt = new DataTable();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetPSCByDenominationID", DenominationID);
            if (myDataSet.Tables.Count > 0)
            {
                if (myDataSet.Tables[0].Rows.Count > 0)
                {
                    //URL
                    //PSC[0] = "http://164.160.104.66:7001/EPay/rest/epayService/";
                    PSC[0] = myDataSet.Tables[0].Rows[0][0].ToString();
                    //TimeOut
                    PSC[1] = myDataSet.Tables[0].Rows[0][1].ToString();
                    //UserName
                    PSC[2] = myDataSet.Tables[0].Rows[0][2].ToString();
                    //UserPassword
                    PSC[3] = myDataSet.Tables[0].Rows[0][3].ToString();
                }
                if (myDataSet.Tables[1].Rows.Count > 0)
                    dt = myDataSet.Tables[1];

            }

            return dt;
        }
        public DataTable GetPSCByID(string[] PSC, int ServiceConfigerationID)
        {
            DataTable dt = new DataTable();
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetPSCByServiceConfigerationID", ServiceConfigerationID);
            if (myDataSet.Tables.Count > 0)
            {
                if (myDataSet.Tables[0].Rows.Count > 0)
                {
                    //URL
                    PSC[0] = myDataSet.Tables[0].Rows[0][0].ToString();
                    //TimeOut
                    PSC[1] = myDataSet.Tables[0].Rows[0][1].ToString();
                    //UserName
                    PSC[2] = myDataSet.Tables[0].Rows[0][2].ToString();
                    //UserPassword
                    PSC[3] = myDataSet.Tables[0].Rows[0][3].ToString();
                }
                if (myDataSet.Tables[1].Rows.Count > 0)
                    dt = myDataSet.Tables[1];

            }

            return dt;
        }
    }
}
