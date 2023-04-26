using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;
using System.Data.SqlClient;

namespace MomknServices.DBLayer
{
    public class DB_AccTypeBalanceTransConfig
    {

        public static void IsEligibleToTransfer(int FromAccounttID,int ToAccountID,out int AccTypeBalanceTransConfigID,out int InTreeFlag,out int IsEligible)
        {
            AccTypeBalanceTransConfigID = 0;
            InTreeFlag = 0;
            IsEligible = 0;
            
           

            using (SqlCommand cmd = new SqlCommand("IsEligibleToTransfer", DB_Connection.DB_SQLConnect()))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FromAcctID", FromAccounttID);
                cmd.Parameters.AddWithValue("@ToAcctID", ToAccountID);
                cmd.Parameters.AddWithValue("@AccTypeBalanceTransConfigID", AccTypeBalanceTransConfigID);
                cmd.Parameters["@AccTypeBalanceTransConfigID"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@InTreeFlag", InTreeFlag);
                cmd.Parameters["@InTreeFlag"].Direction = ParameterDirection.Output;
                cmd.Parameters.AddWithValue("@IsEligible", IsEligible);
                cmd.Parameters["@IsEligible"].Direction = ParameterDirection.Output;




                if (DB_Connection.DB_SQLConnect().State == ConnectionState.Open)
                    cmd.ExecuteNonQuery();

                if (cmd.Parameters["@AccTypeBalanceTransConfigID"].Value != DBNull.Value)
                    AccTypeBalanceTransConfigID = int.Parse(cmd.Parameters["@AccTypeBalanceTransConfigID"].Value.ToString());
                if (cmd.Parameters["@InTreeFlag"].Value != DBNull.Value)
                    InTreeFlag = int.Parse(cmd.Parameters["@InTreeFlag"].Value.ToString());
                IsEligible = int.Parse(cmd.Parameters["@IsEligible"].Value.ToString());



         
            }


        }
    }
}