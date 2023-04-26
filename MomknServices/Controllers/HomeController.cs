
using System.Web.Mvc;

namespace MomknServices.Controllers
{
    [HandleError]
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewData["Message"] = "Welcome to ASP.NET MVC!";

            return View();
        }

        public ActionResult About()
        {
            return View();
        }
        public string Welcome()
        {
            return "This is the Welcome action method...";
        } 

    }
}
