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
    public class StocksController : Controller
    {
        private POSEntities db = new POSEntities();






        public ActionResult StockInventory()
        {
            if (Session["Username"] != null)
            {
                ViewBag.ItemID = new SelectList(db.Items, "ItemID", "ItemName");
                ViewBag.SupplierID = new SelectList(db.Suppliers, "SupplierID", "SupplierName");

                var stocks = db.Stocks.Include(s => s.Item).Include(s => s.Supplier);
                return View(stocks.ToList());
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
            Stock stock = db.Stocks.Find(id);
            if (stock == null)
            {
                return HttpNotFound();
            }
            return View(stock);
        }















        public ActionResult Create()
        {
            ViewBag.ItemID = new SelectList(db.Items, "ItemID", "ItemName");
            ViewBag.SupplierID = new SelectList(db.Suppliers, "SupplierID", "SupplierName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Stock stock)
        {
            if (ModelState.IsValid)
            {
                db.Stocks.Add(stock);
                db.SaveChanges();
                return RedirectToAction("StockInventory");
            }

            ViewBag.ItemID = new SelectList(db.Items, "ItemID", "ItemName", stock.ItemID);
            ViewBag.SupplierID = new SelectList(db.Suppliers, "SupplierID", "SupplierName", stock.SupplierID);
            return View(stock);
        }










        [HttpPost]
        public ActionResult SaveAllItems(List<Stock> addedItems)
        {
            if (addedItems != null && addedItems.Count > 0)
            {
                foreach (var item in addedItems)
                {
                    var stock = new Stock
                    {
                        ItemID = item.ItemID,
                        SupplierID = item.SupplierID,
                        StockQuantity = item.StockQuantity,
                        PurchaseDate = item.PurchaseDate,
                        PurchasedBy = item.PurchasedBy,
                        CreatedOn = DateTime.Now,
                        CreatedBy = Session["Username"].ToString(),
                        CreatedDetail = "IP Address: " + Request.UserHostAddress + ", PC: " + Environment.MachineName
                    };
                    db.Stocks.Add(stock);
                }
                db.SaveChanges();
                TempData["Success"] = "Items saved successfully.";
                return RedirectToAction("StockInventory");

            }
            else
            {
                TempData["Error"] = "No items to save.";
            }

            return RedirectToAction("StockInventory");
        }














        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Stock stock = db.Stocks.Find(id);
            if (stock == null)
            {
                return HttpNotFound();
            }
            ViewBag.ItemID = new SelectList(db.Items, "ItemID", "ItemName", stock.ItemID);
            ViewBag.SupplierID = new SelectList(db.Suppliers, "SupplierID", "SupplierName", stock.SupplierID);
            return View(stock);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Stock stock)
        {
            if (ModelState.IsValid)
            {
                db.Entry(stock).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.ItemID = new SelectList(db.Items, "ItemID", "ItemName", stock.ItemID);
            ViewBag.SupplierID = new SelectList(db.Suppliers, "SupplierID", "SupplierName", stock.SupplierID);
            return View(stock);
        }













        public ActionResult DeleteStock(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Stock stock = db.Stocks.Find(id);
            if (stock == null)
            {
                return HttpNotFound();
            }
            return View(stock);
        }

        [HttpPost, ActionName("DeleteStock")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Stock stock = db.Stocks.Find(id);
            db.Stocks.Remove(stock);
            db.SaveChanges();
            TempData["Success"] = "Record Deleted Successfully.";
            return RedirectToAction("StockInventory");
        }
    }
}
