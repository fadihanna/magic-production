using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;

namespace MomknServices.DBLayer
{
    public class DB_DenominationProviderConfiguration
    {


        public static DenominationProviderConfiguration GetDenominationProviderConfigurationDetails(int DenominationID)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationProviderConfigurationDetails", DenominationID);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    DenominationProviderConfiguration DPC = new DenominationProviderConfiguration();
                    DPC.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    DPC.Name = (ds.Tables[0].Rows[0][1].ToString());
                    DPC.Value = (ds.Tables[0].Rows[0][2].ToString());
                    DPC.DenominationProviderID = int.Parse(ds.Tables[0].Rows[0][3].ToString());
                 

                    return DPC;
                }
            return null;
        }

    }
}