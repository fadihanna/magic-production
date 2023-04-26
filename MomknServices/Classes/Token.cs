using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using NLog;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace MomknServices.Classes
{
    public static class GetToken
    {
        private static readonly string secret = "XCAP05H6LoKvbRRa/QkqLNMI7cOHguaRyHzyg7n5qEkGjQdewhz4SzYh4Fqwjyi3KJHlSXKPwVu2+bXr6Ctpff==";

        public static string GenerateToken(string UserName,int AccountID,string ChannelID,int ExpirationPeriod,int UserId)
        {
            try
            {

                byte[] key = Convert.FromBase64String(secret);
                SymmetricSecurityKey securityKey = new SymmetricSecurityKey(key);
                SecurityTokenDescriptor descriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[] {
                      new Claim(ClaimTypes.Name, UserName+"|"+AccountID.ToString()+"|"+ChannelID+"|"+UserId)}),
                    Expires = DateTime.Now.AddHours(ExpirationPeriod), //DateTime.UtcNow
                    SigningCredentials = new SigningCredentials(securityKey,
                    SecurityAlgorithms.HmacSha256Signature)
                };

                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                JwtSecurityToken token = handler.CreateJwtSecurityToken(descriptor);
                return handler.WriteToken(token);

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        //~GetToken()
        //{

        //}
    }
}