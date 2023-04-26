using System;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;


namespace MomknServices.DBLayer
{
    public class DB_Service
    {
        public bool ActiveService(int ServiceID, int CenterID)
        {
            bool Active;
            DataSet ServicesForm;
            ServicesForm = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetServicesForm", ServiceID, CenterID);
            if (Convert.ToBoolean(ServicesForm.Tables[0].Rows[0]["Active"]))
            {
                Active = true;
            }
            else
            {
                Active = false;
            }

            return Active;

        }

        public string ServiceFees(int ServiceID, string CenterID, float Amount)
        {
            decimal Fees;
            //Fees=DB.ExecuteScalar(DB_Connection.DB_Connect(), "Get_fees_values", ServiceID, CenterID, Amount).ToString();
            DB_Fee.GetFees(ServiceID, (decimal)Amount, int.Parse(CenterID), out Fees);
            return Fees.ToString();

        }
    }
}