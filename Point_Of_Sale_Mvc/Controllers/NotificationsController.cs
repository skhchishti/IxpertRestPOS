using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Point_Of_Sale_Mvc.Models;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class NotificationsController : Controller
    {
        private POSEntities db = new POSEntities();



        public ActionResult ManageNotification()
        {
            string userIpAddress = Request.UserHostAddress;
            string path = Request.Url.AbsolutePath;
            int port = Request.Url.Port;

            return View(db.Notifications.ToList());
        }





        public ActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Notification notification = db.Notifications.Find(id);
            if (notification == null)
            {
                return HttpNotFound();
            }
            return View(notification);
        }









        public ActionResult UpdateNotif(Guid? id)
        {

            if (Session["Username"] != null)
            {
                Notification notification = db.Notifications.Find(id);
                if (notification == null)
                {
                    return HttpNotFound();
                }
                return View(notification);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateNotif(Notification notification)
        {
            if (ModelState.IsValid)
            {
                Notification N_Old = db.Notifications.Where(x => x.NotificationID == notification.NotificationID).AsNoTracking().FirstOrDefault();

                notification.CreatedOn = N_Old.CreatedOn;
                notification.CreatedBy = N_Old.CreatedBy;
                notification.ModifiedOn = DateTime.Now;
                notification.ModifiedBy = Session["Username"].ToString();


                db.Entry(notification).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Notification updated successfully.";
                return RedirectToAction("ManageNotification");
            }

            return View(notification);
        }













        public ActionResult Delete(Guid? id)
        {
            if (Session["Username"] != null)
            {
                Notification notification = db.Notifications.Find(id);
                if (notification == null)
                {
                    return HttpNotFound();
                }
                return View(notification);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        // POST: Notifications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(Guid id)
        {
            Notification notification = db.Notifications.Find(id);
            db.Notifications.Remove(notification);
            db.SaveChanges();
            return RedirectToAction("ManageNotification");
        }
    }
}
