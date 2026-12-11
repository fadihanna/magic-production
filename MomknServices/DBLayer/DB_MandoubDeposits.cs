using MomknServices.Models.MandoubDepositModels;
using System;
using System.Collections.Generic;
using System.Data;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;

namespace MomknServices.DBLayer
{
    public class DB_MandoubDeposits
    {
        public static List<MandoubDepositType> GetTypes()
        {
            var list = new List<MandoubDepositType>();
            DataSet ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "MandoubDeposit_GetTypes");

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    list.Add(new MandoubDepositType
                    {
                        // عدّل أسماء الأعمدة حسب الـ SELECT في الـ Stored Procedure
                        Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                        ArName = row["ArName"] != DBNull.Value ? row["ArName"].ToString() : string.Empty,
                        EnName = row["EnName"] != DBNull.Value ? row["EnName"].ToString() : string.Empty


                    });
                }
            }

            return list;
        }

        // Checks before uploading the receipt file, so no file is uploaded for a request that will be refused
        public static int Validate(int centerId, int depositTypeId, string receiptNo)
        {
            return Convert.ToInt32(DB.ExecuteScalar(
                DB_Connection.DB_Connect(),
                "MandoubDeposit_Validate",
                centerId,
                depositTypeId,
                receiptNo));
        }

        // Returns the new deposit Id, or a negative MandoubDepositResult code
        public static int Add(int centerId, int userId, MandoubDepositRequest request, string receiptKey)
        {
            return Convert.ToInt32(DB.ExecuteScalar(
                DB_Connection.DB_Connect(),
                "MandoubDeposit_Add",
                centerId,
                userId,
                request.DepositTypeId,
                request.Amount,
                request.ReceiptNo,
                request.ReceiptDate.Date,
                receiptKey,
                (object)request.Notes ?? DBNull.Value));
        }

        public static List<MandoubDepositItem> GetByCenter(int centerId, DateTime from, DateTime to)
        {
            var list = new List<MandoubDepositItem>();
            DataSet ds = DB.ExecuteDataset(
                DB_Connection.DB_Connect(),
                "MandoubDeposit_GetByCenter",
                centerId,
                from.Date,
                to.Date);

            if (ds != null && ds.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    list.Add(new MandoubDepositItem
                    {
                        // عدّل أسماء الأعمدة حسب الـ SELECT في الـ Stored Procedure
                        Id = row["Id"] != DBNull.Value ? Convert.ToInt32(row["Id"]) : 0,
                        Amount = row["Amount"] != DBNull.Value ? Convert.ToDecimal(row["Amount"]) : 0m,
                        StatusId = row["StatusId"] != DBNull.Value
    ? (MandoubDepositStatus)Convert.ToInt32(row["StatusId"])
    : default(MandoubDepositStatus),
                        StatusName = row["StatusName"] != DBNull.Value ? row["StatusName"].ToString() : string.Empty
                    });
                }
            }

            return list;
        }
    }
}