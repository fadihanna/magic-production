using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using MomknServices.Models;

namespace MomknServices.DBLayer
{
    public class DB_Denomination
    {

        public static DataTable GetDenominationsDetailsByServiceEntityIDMagic(int ServiceEntityID, decimal APIValue)
        {
            DataTable dt = null;
            DataSet ds;
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsByServiceEntityIDMagic", ServiceEntityID, APIValue);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                    return dt = ds.Tables[0];
            return null;
        }
        public static DataTable GetDenominationsDetailsByServiceEntityID(int ServiceEntityID, decimal  APIValue)
        {
            DataTable dt=null;
            DataSet ds;
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsByServiceEntityID", ServiceEntityID, APIValue);
            if(ds.Tables.Count>0)
                if(ds.Tables[0].Rows.Count>0)
            return dt=ds.Tables[0];
            return null;
        }
        public static Denomination GetDenominationsDetailsPartner(int OldServiceId, decimal Value, string BillerId)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsPartner", OldServiceId, Value, BillerId);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    D.Name = ds.Tables[0].Rows[0][1].ToString();
                    D.Value = decimal.Parse(ds.Tables[0].Rows[0][2].ToString());
                    D.ServiceID = int.Parse(ds.Tables[0].Rows[0][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[0][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[0][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[0][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[0][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[0][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[0][11].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][12].ToString()))
                    {
                        D.Partner = int.Parse(ds.Tables[0].Rows[0][12].ToString());
                    }
                    return D;
                }
            return null;
        }

        public static Denomination GetDenominationsDetails(int OldServiceId, decimal Value,string BillerId)
        {

            
            DataSet ds=null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetails", OldServiceId, Value, BillerId);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    D.Name = ds.Tables[0].Rows[0][1].ToString();
                    D.Value =decimal.Parse( ds.Tables[0].Rows[0][2].ToString());
                    D.ServiceID = int.Parse (ds.Tables[0].Rows[0][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[0][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[0][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[0][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[0][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[0][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[0][11].ToString());
                    return D;
                }
            return null;
        }

        public static Denomination GetDenominationsDetails(int Denomination)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsByID", Denomination);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    D.Name = ds.Tables[0].Rows[0][1].ToString();
                    D.Value = decimal.Parse(ds.Tables[0].Rows[0][2].ToString());
                    D.ServiceID = int.Parse(ds.Tables[0].Rows[0][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[0][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[0][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[0][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[0][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[0][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[0][11].ToString());
                    D.PathClass = (ds.Tables[0].Rows[0][12].ToString());
                    D.Inquirable = bool.Parse(ds.Tables[0].Rows[0][13].ToString());
                    D.BillPaymentModeID = int.Parse(ds.Tables[0].Rows[0][14].ToString());
                    return D;
                }
            return null;
        }
        public static Denomination GetDenominationsDetailsPartner(int Denomination)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsByIDPartner", Denomination);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    D.Name = ds.Tables[0].Rows[0][1].ToString();
                    D.Value = decimal.Parse(ds.Tables[0].Rows[0][2].ToString());
                    D.ServiceID = int.Parse(ds.Tables[0].Rows[0][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[0][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[0][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[0][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[0][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[0][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[0][11].ToString());
                    D.PathClass = (ds.Tables[0].Rows[0][12].ToString());
                    D.Inquirable = bool.Parse(ds.Tables[0].Rows[0][13].ToString());
                    D.BillPaymentModeID = int.Parse(ds.Tables[0].Rows[0][14].ToString());
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][15].ToString()))
                    {
                        D.Partner = int.Parse(ds.Tables[0].Rows[0][15].ToString());
                    }
                    return D;
                }
            return null;
        }
        public static Denomination GetDenominationsDetailsCustom(int OldServiceId, decimal Value, string BillerId)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsCustom", OldServiceId, Value, BillerId);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    D.Name = ds.Tables[0].Rows[0][1].ToString();
                    D.Value = decimal.Parse(ds.Tables[0].Rows[0][2].ToString());
                    D.ServiceID = int.Parse(ds.Tables[0].Rows[0][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[0][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[0][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[0][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[0][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[0][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[0][11].ToString());
                    D.NameAr = ds.Tables[0].Rows[0][12].ToString();
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][16].ToString()))
                    {
                        D.Partner = int.Parse(ds.Tables[0].Rows[0][16].ToString());
                    }
                    return D;
                }
            return null;
        }

        public static Denomination GetDenominationsDetailsCustom(int Denomination)
        {


            DataSet ds = null;
            //[Name],[Value],[ServiceID],[OldDenominationID],[PaymentTypeID],[Status],[CurrencyID],[APIValue],[MinValue],[MaxValue],[Interval]
            ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsByIDCustom", Denomination);
            if (ds.Tables.Count > 0)
                if (ds.Tables[0].Rows.Count > 0)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[0][0].ToString());
                    D.Name = ds.Tables[0].Rows[0][1].ToString();
                    D.Value = decimal.Parse(ds.Tables[0].Rows[0][2].ToString());
                    D.ServiceID = int.Parse(ds.Tables[0].Rows[0][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[0][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[0][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[0][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[0][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[0][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[0][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[0][11].ToString());
                    D.PathClass = (ds.Tables[0].Rows[0][12].ToString());
                    D.Inquirable = bool.Parse(ds.Tables[0].Rows[0][13].ToString());
                    D.BillPaymentModeID = int.Parse(ds.Tables[0].Rows[0][14].ToString());
                    D.NameAr = ds.Tables[0].Rows[0][15].ToString();
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0][16].ToString()))
                    {
                        D.Partner = int.Parse(ds.Tables[0].Rows[0][16].ToString());
                    }
                    return D;
                }
            return null;
        }
        public static List<Denomination> GetDenominationsDetailsByServiceID(int ServiceID)
        {

            List<Denomination> DL = new List<Denomination>();

            DataSet ds = DB.ExecuteDataset(DB_Connection.DB_Connect(), "GetDenominationsDetailsByServiceID", ServiceID);
            if (ds.Tables.Count > 0)
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    Denomination D = new Denomination();
                    D.ID = int.Parse(ds.Tables[0].Rows[i][0].ToString());
                    D.Name = ds.Tables[0].Rows[i][1].ToString();
                    D.Value = decimal.Parse(ds.Tables[0].Rows[i][2].ToString());
                    D.ServiceID = int.Parse(ds.Tables[0].Rows[i][3].ToString());
                    D.OldDenominationID = ds.Tables[0].Rows[i][4].ToString();
                    D.PaymentTypeID = int.Parse(ds.Tables[0].Rows[i][5].ToString());
                    D.Status = int.Parse(ds.Tables[0].Rows[0][6].ToString());
                    D.CurrencyID = int.Parse(ds.Tables[0].Rows[i][7].ToString());
                    D.APIValue = decimal.Parse(ds.Tables[0].Rows[i][8].ToString());
                    D.MinValue = decimal.Parse(ds.Tables[0].Rows[i][9].ToString());
                    D.MaxValue = decimal.Parse(ds.Tables[0].Rows[i][10].ToString());
                    D.Interval = int.Parse(ds.Tables[0].Rows[i][11].ToString());
                    D.PathClass = (ds.Tables[0].Rows[i][12].ToString());
                    D.Inquirable = bool.Parse(ds.Tables[0].Rows[i][13].ToString());
                    D.BillPaymentModeID = int.Parse(ds.Tables[0].Rows[i][14].ToString());
                    DL.Add(D);
                }
            return DL;
        }
    }
}