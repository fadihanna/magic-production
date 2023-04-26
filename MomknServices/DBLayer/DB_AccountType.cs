using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MomknServices.Classes
{
    public class DB_AccountType
    {
        public enum AccountType
        {

            Admin = 1, SalesManager = 2, AreaManager = 3, Supervisor = 4, Rep = 5, Reserved = 6, Merchant = 7, Agent = 8,Distrbutier=9, SubDistrbutier=10,Entity=11,Consumer=12
        }
    }
}