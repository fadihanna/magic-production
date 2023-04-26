using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using System.Data;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using MomknEncryption;

namespace MomknServices.Classes
{
    public static class Validates
    {
        //--
        static string ConnectionString2 = System.Configuration.ConfigurationManager.ConnectionStrings["MomknConnection"].ConnectionString;
        public static bool CheckLimit(int ServId, float Amt, out Single MaxLimit, out Single MinLimit, out string Msg )
        {
            bool flag = false;
            Msg = "";
            // MaxLimit = Single.Parse(DB.ExecuteScalar(ConnectionString2, "GetLimit", (ServId)).ToString());
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetLimit", ServId);

            MaxLimit = Convert.ToSingle(myDataSet.Tables[0].Rows[0][1]);
            MinLimit = Convert.ToSingle(myDataSet.Tables[0].Rows[0][0]);

            if (MaxLimit != 0 && Amt > MaxLimit)
            {
                flag = true;
                Msg = " لا يسمح بقيمه اكبر من " + MaxLimit + " جنيها ";
            }
            else if (MinLimit != 0 && Amt < MinLimit)
            {
                flag = true;
                Msg = " لا يسمح بقيمه اقل من " + MinLimit + " جنيها ";
            }

            if (flag)
                return false;
            else
                return true;
        }

        public static bool CheckTopUpLimit(string Provider,int CenterId)
        {
            int flag = 1;
           
          
          
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "GetLimitTopUp", Provider, CenterId);

            flag = Convert.ToInt32(myDataSet.Tables[0].Rows[0][0]);

        

            if (flag==0)
                return false;
            else
                return true;
        }

        public static bool CheckInteger(string Val)
        {
            
            foreach (char c in Val)
            {
                if (!Char.IsNumber(c))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool CheckJSON(this string s)
        {
            try
            {
                JToken.Parse(s);
                return true;
            }
            catch (JsonReaderException ex)
            {
                //Trace.WriteLine(ex);
                return false;
            }
        }

        public static bool CheckLandLineNumber(string Number)
        {
            Regex rgx1 = new Regex(@"^(03|068|097|082|057|064|095|050|048|066|065|062|069|055|088|013|045|084|047|093|096|013|055|092|040|046|086)[0-9]{7}$");
            Regex rgx2= new Regex(@"^(02)[0-9]{8}$");
            if (rgx1.IsMatch(Number))
            {
                return true;
            }
            else if (rgx2.IsMatch(Number))
            {
                return true;
            }
            else
            {
                return false;
            }
        
        }

        public static bool CheckEmptyString(string S) 
        {
            
            if (!string.IsNullOrEmpty(S))
            {
                return true;
            }
            else 
            {
                return false;
            }
        }


        public static bool CheckMobileNumber(string s) 
        {
            Regex rgx = new Regex(@"^[0-9]{11}$");
            if (rgx.IsMatch(s))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public static bool CheckSSN(string s)
        {
            Regex rgx = new Regex(@"^[0-9]{14}$");
            if (rgx.IsMatch(s))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static bool CheckDate(string From, string To) 
        {
            int value = DateTime.Compare(Convert.ToDateTime(From), Convert.ToDateTime(To));

            // checking 
            if ((value > 0) || (value==0))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public static bool Authenticate(string UserName, string Password, string CenterID,out int UserId)
        {
            UserId = 0;
            Password = Hash.Encrypt(Password);
            
            DataSet myDataSet = DB.ExecuteDataset(ConnectionString2, "ValidateUser_withreqip", UserName, Password, int.Parse(CenterID), HttpContext.Current.Request.UserHostAddress);
            if (myDataSet.Tables.Count > 0)
            {
                if (myDataSet.Tables[0].Rows.Count > 0)
                {
                    UserId = int.Parse(myDataSet.Tables[0].Rows[0]["Id"].ToString());
                    return true;
                }
                else
                {
                    UserId = -1;
                    return false;
                }
            }
            else
                return false;
        }
    }
}