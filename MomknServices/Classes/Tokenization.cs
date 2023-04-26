using Microsoft.IdentityModel.Tokens;
using MomknServices.Models;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using DB = Microsoft.ApplicationBlocks.Data.SqlHelper;
using MomknServices.Models;

namespace MomknServices.Classes
{
    public class Tokenization : ActionFilterAttribute
    {
        private static readonly string secret = "XCAP05H6LoKvbRRa/QkqLNMI7cOHguaRyHzyg7n5qEkGjQdewhz4SzYh4Fqwjyi3KJHlSXKPwVu2+bXr6Ctpff==";
        
        public static UserData AccountData;
        public string CheckToken()
        {
            try
            {
                var requests = HttpContext.Current.Request;
                var headers = requests.Headers;
                string token = headers.GetValues("Authorization").First().Substring(7);
                byte[] key = Convert.FromBase64String(secret);
                SymmetricSecurityKey securityKey = new SymmetricSecurityKey(key);
                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var validations = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                }; SecurityToken cc = null;

                var claims = handler.ValidateToken(token, validations, out cc);
                var UserDataa = claims.Identity.Name;
               

                HttpContext.Current.Request.Headers.Add("LoginedUser", UserDataa);



                
              

              
                return UserDataa;

            }
            catch (Exception ex)
            {
                var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Invalid Token" };
                throw new HttpResponseException(msg);
            }
        }
        public override void OnActionExecuting(HttpActionContext filterContext)
        {
            try
            {
                var requests = filterContext.Request;
                var headers = requests.Headers;
                string token = headers.GetValues("Authorization").First().Substring(7);
                CheckToken();
                UserData LoginedUser = new Models.UserData();
                LoginedUser = LoginedUser.GetLoginUser(HttpContext.Current.Request);

                //string AccountID = HttpContext.Current.Request.GetOwinContext().Authentication.User.Claims.Where(c => c.Type == ClaimTypes.UserData).Single().Value;
                //string Imei = HttpContext.Current.Request.GetOwinContext().Authentication.User.Claims.Where(c => c.Type == ClaimTypes.SerialNumber).Single().Value;
                int TokenValidity = Convert.ToInt32(DB.ExecuteScalar(DBLayer.DB_Connection.DB_Connect(), "CheckTokenValidityNew", Convert.ToInt32(LoginedUser.AccountID), token, LoginedUser.ChannelIdentifier,LoginedUser.UserId));
                if (TokenValidity == 0)
                {
                    var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Invalid Token" };
                    throw new HttpResponseException(msg);

                }
             
            }
            catch (Exception ex)
            {
                var msg = new HttpResponseMessage(HttpStatusCode.Unauthorized) { ReasonPhrase = "Invalid Token" };
                throw new HttpResponseException(msg);
            }
        }

    }

}