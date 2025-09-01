using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using Point_Of_Sale_Mvc.Models;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class HomeController : Controller
    {
        private POSEntities db = new POSEntities();






        public ActionResult Index(Notification notification)
        {
            if (Session["Username"] != null)
            {
                ViewBag.Items = db.Items.Count();
                ViewBag.sales = db.Order_Master.Where(x => x.OrderStatus != "On Hold").Count();
                ViewBag.runningOrders = db.Order_Master.Where(x => x.OrderStatus == "On Hold").Count();
                ViewBag.users = db.Users.Count();
                ViewBag.revenue = db.Order_Master.Where(x => x.OrderStatus != "On Hold").Sum(x => x.InvoiceTotal);
                ViewBag.revenueToRcv = db.Order_Master.Where(x => x.OrderStatus == "On Hold").Sum(x => x.InvoiceTotal);
                ViewBag.Orderdate = db.Order_Master.Select(x => x.OrderDate);

                return View(db.Notifications.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        public ActionResult ErrorPage()
        {
            return View();
        }

        public ActionResult PowerBI()
        {
            return View();
        }

        public ActionResult AccessDenied()
        {
            return View();
        }

        public ActionResult MainMenu()
        {
            if (Session["Username"] != null)
            {
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }


        public ActionResult GetMonthlyRevenue()
        {
            var currentDate = DateTime.Now;
            var startOfMonth = new DateTime(currentDate.Year, currentDate.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);

            var revenueData = db.Order_Master
                .Where(o => o.OrderDate >= startOfMonth && o.OrderDate <= endOfMonth)
                .GroupBy(o => o.OrderDate)
                .Select(g => new
                {
                    Date = g.Key,
                    Revenue = g.Sum(o => o.InvoiceTotal)
                })
                .OrderBy(d => d.Date)
                .ToList();

            return Json(revenueData, JsonRequestBehavior.AllowGet);
        }





        public ActionResult SetLanguage(string lang)
        {
            if (!string.IsNullOrWhiteSpace(lang))
            {
                HttpCookie cookie = new HttpCookie("lang", lang)
                {
                    Expires = DateTime.Now.AddYears(1)
                };
                Response.Cookies.Add(cookie);
            }

            string returnUrl = Request.UrlReferrer?.ToString() ?? "/";
            return Redirect(returnUrl);
        }





    }
}