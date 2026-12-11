using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;

namespace MomknServices.DBLayer
{
    public class DB_DenominationServiceProvider
    {
       
       
        public static DenominationServiceProvider GetDenominationServiceProviderDetails(int DenominationID)
        {

            
            DataSet ds=null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationServiceProviderDetails", DenominationID);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DenominationServiceProvider DS = new DenominationServiceProvider();
                    DS.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    DS.DenominationID = int.Parse(ds.Tables[0].Rows[0][1].ToString());
                    DS.ServiceProviderID = int.Parse( ds.Tables[0].Rows[0][2].ToString());
                    DS.Balance = decimal.Parse (ds.Tables[0].Rows[0][3].ToString());
                    DS.Status = int.Parse(ds.Tables[0].Rows[0][4].ToString());
                    DS.ProviderCode = (ds.Tables[0].Rows[0][5].ToString());
                    DS.ProviderAmount = decimal.Parse(ds.Tables[0].Rows[0][6].ToString());
                    DS.OldServiceId = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    DS.ProviderHasFees = bool.Parse(ds.Tables[0].Rows[0][8].ToString());
             
                    return DS;
                }
            return null;
        }


        public static DenominationServiceProvider GetDenominationServiceProviderDetailsCustom(int DenominationID)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationServiceProviderDetailsCustom", DenominationID);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DenominationServiceProvider DS = new DenominationServiceProvider();
                    DS.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    DS.DenominationID = int.Parse(ds.Tables[0].Rows[0][1].ToString());
                    DS.ServiceProviderID = int.Parse(ds.Tables[0].Rows[0][2].ToString());
                    DS.Balance = decimal.Parse(ds.Tables[0].Rows[0][3].ToString());
                    DS.Status = int.Parse(ds.Tables[0].Rows[0][4].ToString());
                    DS.ProviderCode = (ds.Tables[0].Rows[0][5].ToString());
                    DS.ProviderAmount = decimal.Parse(ds.Tables[0].Rows[0][6].ToString());
                    DS.OldServiceId = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    DS.ProviderHasFees = bool.Parse(ds.Tables[0].Rows[0][8].ToString());
                    DS.NameAr = ds.Tables[0].Rows[0][9].ToString();
                    DS.Partner = int.Parse(ds.Tables[0].Rows[0][10].ToString());

                    return DS;
                }
            return null;
        }

    }
}