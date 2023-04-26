using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MomknServices.Classes
{
    public class MomknAuthenticationModuel : ApiController,IHttpModule
    {
        public new void Dispose()
        {

        }

        public void Init(HttpApplication context)
        {
            context.AuthenticateRequest += Context_AuthenticateRequest;
            context.EndRequest += Context_EndRequest;
        }

        private void Context_EndRequest(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void Context_AuthenticateRequest(object sender, EventArgs e)
        {

            var httpApp = sender as HttpApplication;
            if (httpApp != null)
            {
                if (httpApp.Context.Request.Url.ToString() != "")
                {
                    var identity = User.Identity as ClaimsIdentity;
                    if (identity != null)
                    {
                        IEnumerable<Claim> claims = identity.Claims;
                        var name = claims.Where(p => p.Type == "name").FirstOrDefault()?.Value;
                        Object O= new
                        {
                            data = name
                        };

                    }

                }
            }
            else
            {
                httpApp.Context.Response.End();
               
            }
        }
    }


    //public class Validate : ApiController
    //{

    //    public Object GetData()
    //    {
    //        var identity = User.Identity as ClaimsIdentity;
    //        if (identity != null)
    //        {
    //            IEnumerable<Claim> claims = identity.Claims;
    //            var name = claims.Where(p => p.Type == "name").FirstOrDefault()?.Value;
    //            return new
    //            {
    //                data = name
    //            };

    //        }
    //        return null;
    //    }
       
    //}
}