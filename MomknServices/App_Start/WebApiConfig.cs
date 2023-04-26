using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace MomknServices
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            config.SuppressDefaultHostAuthentication();
            config.Filters.Add(new HostAuthenticationFilter(OAuthDefaults.AuthenticationType));
            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
              name: "CheckVoucherApi",
              routeTemplate: "api/accounts/{AccountID}/services/{DenominationID}/CheckVoucher",
              defaults: new { controller = "accounts", action = "CheckVoucher" }
          );

            config.Routes.MapHttpRoute(
               name: "ActivateVoucherApi",
               routeTemplate: "api/accounts/{AccountID}/services/{DenominationID}/ActivateVoucher",
               defaults: new { controller = "accounts", action = "ActivateVoucher" }
           );

            config.Routes.MapHttpRoute(
              name: "SubTreeApi",
              routeTemplate: "api/accounts/{id}/accounts",
              defaults: new { controller = "accounts", action = "GetSubTree", id = RouteParameter.Optional }
          );
            config.Routes.MapHttpRoute(
              name: "FeesApi",
              routeTemplate: "api/services/{id}/fees",
              defaults: new { controller = "services", action = "fees" }
          );

            config.Routes.MapHttpRoute(
               name: "CommissionsApi",
               routeTemplate: "api/services/{id}/commissions",
               defaults: new { controller = "services", action = "commissions", id = RouteParameter.Optional }
           );
            config.Routes.MapHttpRoute(
               name: "TransactopnsApi",
               routeTemplate: "api/transactions/{id}/confirm",
               defaults: new { controller = "Transactions", action = "transactions", id = RouteParameter.Optional }
            );
            config.Routes.MapHttpRoute(
               name: "PaymentApi",
               routeTemplate: "api/services/{id}/payment",
               defaults: new { controller = "services", action = "payment", id = RouteParameter.Optional }
            );
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}/{id}",
                 defaults: new
                 {
                     action = RouteParameter.Optional,
                     id = RouteParameter.Optional
                 }
            );
        }
    }
}
