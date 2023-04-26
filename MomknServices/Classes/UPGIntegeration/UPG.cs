using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MomknServices.Models;
using System.Net;
using System.IO;
using System.Web.Script.Serialization;
using System.Security.Cryptography;
using System.Data;

namespace MomknServices.Classes.UPGIntegeration
{
    public class UPG
    {
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        DataRow[] dr;

       
        private string[] pSC;
        public string[] PSC
        {
            get { return pSC; }
            set { pSC = value; }
        }

        private string Key;
        public string key
        {
            get { return Key; }
            set { Key = value; }
        }
        static protected string MerchantId;
        static protected string TerminalId;
        #region NotUsed
        //static string UserId = GetData.return_user(10).ToString();
        //static string Pass = GetData.return_password(10).ToString();
        //static string Paramater = GetData.return_Paramater(10).ToString();

        //private int AmountTrxn;
        //public int amountTrxn
        //{
        //    get { return AmountTrxn; }
        //    set { AmountTrxn = value; }
        //}

        //private int Currency;
        //public int currency
        //{
        //    get { return Currency; }
        //    set { Currency = value; }
        //}

        //private string MerchantReference;
        //public string merchantReference
        //{
        //    get { return MerchantReference; }
        //    set { MerchantReference = value; }
        //}

        //private bool TahweelQR;
        //public bool tahweelQR
        //{
        //    get { return TahweelQR; }
        //    set { TahweelQR = value; }
        //}

        //private bool mVisaQR;
        //public bool mvisaQR
        //{
        //    get { return mVisaQR; }
        //    set { mVisaQR = value; }
        //}

        //private string Validity;
        //public string validity
        //{
        //    get { return Validity; }
        //    set { Validity = value; }
        //}


        //private string ConsumerMobileNumber;
        //public string consumerMobileNumber
        //{
        //    get { return ConsumerMobileNumber; }
        //    set { ConsumerMobileNumber = value; }
        //}

        //private string LoyaltyNumber;
        //public string loyaltyNumber
        //{
        //    get { return LoyaltyNumber; }
        //    set { LoyaltyNumber = value; }
        //}

        //private string CustomerLabel;
        //public string customerLabel
        //{
        //    get { return CustomerLabel; }
        //    set { CustomerLabel = value; }
        //}

        //private string PurposeOfTransaction;
        //public string purposeOfTransaction
        //{
        //    get { return PurposeOfTransaction; }
        //    set { PurposeOfTransaction = value; }
        //}


        //private string BillNumber;
        //public string billNumber
        //{
        //    get { return BillNumber; }
        //    set { BillNumber = value; }
        //}


        //private bool Tip;
        //public bool tip
        //{
        //    get { return Tip; }
        //    set { Tip = value; }
        //}

        //private decimal ConvenienceFeeFixed;
        //public decimal convenienceFeeFixed
        //{
        //    get { return ConvenienceFeeFixed; }
        //    set { ConvenienceFeeFixed = value; }
        //}

        //private decimal ConvenienceFeePercentage;
        //public decimal convenienceFeePercentage
        //{
        //    get { return ConvenienceFeePercentage; }
        //    set { ConvenienceFeePercentage = value; }
        //}

        #endregion

        //private string merchantId;
        //protected string MerchantId
        //{
        //    get { return merchantId; }
        //    set { merchantId = value; }
        //}

        //private string terminalId;
        //protected string TerminalId
        //{
        //    get { return terminalId; }
        //    set { terminalId = value; }
        //}

        private string dateTimeLocalTrxn = DateTime.Now.ToString("yyMMddhhmmss");
        protected string DateTimeLocalTrxn
        {

            get { return dateTimeLocalTrxn; }
            set { dateTimeLocalTrxn = value; }
        }

        private string secureHash;
        protected string SecureHash
        {
            get { return secureHash; }
            set { secureHash = value; }
        }


        private int DenominationId;
        public int denominationId
        {
            get { return DenominationId; }
            set { DenominationId = value; }
        }


        private static string ByteToString(byte[] buff)
        {
            string sbinary = "";

            for (int i = 0; i < buff.Length; i++)
            {
                sbinary += buff[i].ToString("X2"); // hex format
            }
            return (sbinary);
        }
        private static string Hmacsha256(string key, string _DateTimeLocalTrxn, string _MerchantId, string _TerminalId)
        {
            System.Text.ASCIIEncoding encoding = new System.Text.ASCIIEncoding();
            byte[] keyByte = StringToByteArray(key);

            string message = "DateTimeLocalTrxn=" + _DateTimeLocalTrxn + "&MerchantId=" + _MerchantId + "&TerminalId=" + _TerminalId;
            HMACSHA256 hmacsha256 = new HMACSHA256(keyByte);
            byte[] messageBytes = encoding.GetBytes(message);
            byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
            return ByteToString(hashmessage).ToLower();


        }
        private static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }



        public  UPG()
        {

            //Integeration.Instance.DenominationID = DenominationId;
            DataTable dt = Integeration.Instance.GetPSC(PSC,DenominationId);

            dr = dt.Select("Name= 'Key'");
            Key = (dr[0][1].ToString());

            dr = dt.Select("Name= 'MerchantId'");
            MerchantId = (dr[0][1].ToString());

            dr = dt.Select("Name= 'TerminalId'");
            TerminalId = (dr[0][1].ToString());
            //DateTimeLocalTrxn = _DateTimeLocalTrxn;
            SecureHash = GenerateSecureHash();
        }

        protected string GenerateSecureHash()
        {
            //dateTimeLocalTrxn = "201910164440";
           


            return Hmacsha256(Key, DateTimeLocalTrxn, MerchantId, TerminalId);

        }

        ~UPG()
        {

        }
    }

}