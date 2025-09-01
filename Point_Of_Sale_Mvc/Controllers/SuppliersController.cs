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
    public class SuppliersController : Controller
    {
        private POSEntities db = new POSEntities();







        public ActionResult SupplierList()
        {
            if (Session["Username"] != null)
            {
                return View(db.Suppliers.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }











        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Supplier supplier = db.Suppliers.Find(id);
            if (supplier == null)
            {
                return HttpNotFound();
            }
            return View(supplier);
        }










        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Supplier supplier)
        {
            if (db.Suppliers.Where(x => x.SupplierName == supplier.SupplierName && x.Phone == supplier.Phone).Count() > 0)
            {
                TempData["Error"] = "Supplier info already exists.";
                return RedirectToAction("SupplierList");
            }
            else
            {
                supplier.CreatedDateTime = DateTime.Now;
                supplier.CreatedBy = Session["Username"].ToString();

                db.Suppliers.Add(supplier);
                db.SaveChanges();
                TempData["Success"] = "Supplier added successfully.";
                return RedirectToAction("SupplierList");
            }
        }










        public ActionResult EditSupplier(int? id)
        {
            if (Session["Username"] != null)
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Supplier supplier = db.Suppliers.Find(id);
                if (supplier == null)
                {
                    return HttpNotFound();
                }
                return View(supplier);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }


        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditSupplier(Supplier supplier)
        {
            if (db.Suppliers.Any(x => x.SupplierName == supplier.SupplierName && x.SupplierID != supplier.SupplierID))
            {
                ViewBag.Error = "Same Supplier Already Exists.";
                return View(supplier);
            }

            Supplier supplierOld = db.Suppliers.Where(x => x.SupplierID == supplier.SupplierID).AsNoTracking().FirstOrDefault();


            supplier.CreatedBy = supplierOld.CreatedBy;
            supplier.CreatedDateTime = supplierOld.CreatedDateTime;
            supplier.ModifiedDateTime = DateTime.Now;
            supplier.ModifiedBy = Session["Username"].ToString();

            db.Entry(supplier).State = EntityState.Modified;
            db.SaveChanges();
            TempData["Success"] = "Record Updated Successfully.";
            return RedirectToAction("SupplierList");

        }











        public ActionResult Delete(int? id)
        {
            if (Session["Username"] != null)
            {
                if (id == null)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
                Supplier supplier = db.Suppliers.Find(id);
                if (supplier == null)
                {
                    return HttpNotFound();
                }
                return View(supplier);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }


        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Supplier supplier = db.Suppliers.Find(id);
            db.Suppliers.Remove(supplier);
            db.SaveChanges();
            return RedirectToAction("SupplierList");
        }

    }
}
