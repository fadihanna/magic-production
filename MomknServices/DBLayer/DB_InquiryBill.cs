using MomknServices.Models;
using System;
using System.Collections.Generic;
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_InquiryBill
    {


        public static int AddInquiryBill(int ProviderServiceResponseID ,int Sequence,decimal Amount)
        {
            
                return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[AddInquiryBill]", ProviderServiceResponseID,Sequence ,Amount));
        }

        public static int CheckBillAmountExist(int Brn, decimal Amount)
        {
            return Convert.ToInt32(DB.ExecuteScalar(DB_Connection.DB_Connect(), "[CheckBillAmountExist]", Brn, Amount));
        }
        public static List<InquiryBill> GetInquiryBillSequence(int ProviderServiceRequestFeesID)
        {
            List<InquiryBill> IBList = new List<Models.InquiryBill>();
            DataSet ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetInquiryBillSequence", ProviderServiceRequestFeesID);

            if (ds.Tables.Count > 0)
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    InquiryBill IB = new Models.InquiryBill();
                    IB.ID= int.Parse(ds.Tables[0].Rows[i][0].ToString());
                    IB.Amount= decimal.Parse(ds.Tables[0].Rows[i][1].ToString());
                    IB.Sequence= int.Parse(ds.Tables[0].Rows[i][2].ToString());
                    IB.ProviderServiceResponseID = int.Parse(ds.Tables[0].Rows[i][3].ToString());
                    IBList.Add(IB);
                }

            return IBList;
        }

        //}
        //public static void UpdateRequestStatus(int RequestStatus, int NewRequestId)
        //{


        //    DB.ExecuteNonQuery(DB_Connection.DB_Connect(), "[UpdateRequestStatus]", RequestStatus, NewRequestId).ToString();


        //}


    }
}