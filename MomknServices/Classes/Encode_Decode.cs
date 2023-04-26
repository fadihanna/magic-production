using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;

namespace MomknServices.Classes
{
    public class Encode_Decode
    {
        public  string DecodeFromUTF8(String strn)
        {
            
            byte[] EncodedBytes = Encoding.UTF8.GetBytes(strn);

            byte[] UniCodeBytes = Encoding.Convert(Encoding.UTF8, Encoding.Unicode, EncodedBytes);
            return Encoding.UTF8.GetString(EncodedBytes);
            //return Encoding.Unicode.GetString(EncodedBytes);
        }
    }
}