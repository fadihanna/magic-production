using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using System;

namespace MomknServices.DBLayer
{
    public class DB_MessageMapping
    {
        public enum MomknMessage
        {
            Sucess = 1,
            FailedTrx = 2,
            PendingTrx = 3,
            UnderProcessing = 4,
            InsufficientBalance = 5,
            GeneralError = 6,
            DupplicatedTrx = 7,
            ServiceUnavailable = 8,
            MustChangePassword = 9,
            InvalidInterval = 10,
            InvalidAmount = 11,
            InvalidData = 12,
            SucceesfulCancelation = 13,
            RequestNotFound = 14,
            MissingData = 15,
            RequestAlreadyExists = 16,
            TransactionRefunded = 17,
            ProviderError = 18,
            NoDataFounded = 19,
            PasswordChangedSuccess = 20,
            InActiveService = 21,
            AmountNotMatched = 22,
            MobileAlreadyExist = 23,
            AccountCreationUnderProcess = 24,
            Reserved = 25,
            MustInputOTP = 26,
            InActiveAccount = 27,
            CannotUsedOldPassword = 28,
            InvalidPasswordFormat = 29,
            TimeExceedLimit = 30,
            InvalidOTP = 31,
            TrialsExceedLimit = 32,
            ExceededLimit = 33,
            InvalidMobileNumber = 34,
            VoucherExceededLimit = 35,
            InvalidNationalID = 36,
            InvalidTelephoneNumber = 37,
            DupplicatedRefund = 38,
            DupplicatedRequest = 39,
            PreviousRequestUnderProcess = 40,
            InvalidBillingAccount = 43,
            NotTransferToSameAccount = 44,
            NoBillsFound = 49,
            RequiredQuantityNotAvailable = 54,
            ServiceListUpToDate = 67,
            CannotTransferBalanceToClosedAccount = 71,
            MessageSentMoMobileNumber = 184,
            CannotProceedRequestPleaseContactCallCenter = 185,
            NotAllowedToTransfer = 201,
            SucessButHaveUnpaidBills = 257,
            DuplicatedSeedingAccounts = 284,
            NotTransferToThisAccount = 296,
        }
        public static DataTable GetMessage(int ID, int ProviderID,string Lang)
        {
            DataTable dt=new DataTable();
            DataSet ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetMessage", ID, ProviderID, Lang);
            if (ds.Tables.Count > 0)
                dt = ds.Tables[0];
         

            return dt;
        }

        public static string ReplaceMessage(string Msg,decimal Min,decimal Max,int Interval)
        {
            Min = Math.Round(Min, 2);
            Max = Math.Round(Max, 2);
            Msg = Msg.Replace("MINAMOUNT", Min.ToString());
            Msg = Msg.Replace("MAXAMOUNT", Max.ToString());
            Msg = Msg.Replace("MINUTESCOUNT", Interval.ToString());
          
            return Msg;
        }

    }
}