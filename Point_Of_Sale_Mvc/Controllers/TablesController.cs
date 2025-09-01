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
    public class TablesController : Controller
    {
        private POSEntities db = new POSEntities();





        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Table table = db.Tables.Find(id);
            if (table == null)
            {
                return HttpNotFound();
            }
            return View(table);
        }







        public ActionResult ManageTables()
        {
            if (Session["Username"] != null)
            {
                string username = Session["Username"].ToString();
                ViewBag.Role = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

                return View();

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        [HttpPost]
        public ActionResult ManageTables(Table table)
        {
            if (db.Tables.Where(x => x.TableNumber == table.TableNumber).Count() > 0)
            {
                TempData["Error"] = "Table number: " + table.TableNumber + " already exists.";
                return RedirectToAction("ManageTables");
            }
            else
            {
                table.CreatedOn = DateTime.Now;
                table.CreatedBy = Session["Username"].ToString();
                table.IsAvailable = true;

                db.Tables.Add(table);
                db.SaveChanges();
                TempData["Success"] = "Successfully added table number: " + table.TableNumber;
                return RedirectToAction("ManageTables");
            }
        }







        public ActionResult EditTable(int? id)
        {
            if (Session["Username"] != null)
            {
                Table table = db.Tables.Find(id);
                if (table == null)
                {
                    return HttpNotFound();
                }
                return View(table);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }




        [HttpPost]
        public ActionResult EditTable(Table table)
        {
            if (db.Tables.Any(x => x.TableNumber == table.TableNumber && x.TableID != table.TableID))
            {
                ViewBag.Error = "Table number: " + table.TableNumber + " already exists.";
                return View(table);
            }

            var tblOld = db.Tables.AsNoTracking().FirstOrDefault(x => x.TableID == table.TableID);
            if (tblOld == null)
            {
                return HttpNotFound();
            }

            if (tblOld.TableNumber != table.TableNumber)
            {
                bool isInUse = db.Order_Master.Any(o => o.TableNo == tblOld.TableNumber && o.OrderStatus == "On Hold");

                if (isInUse)
                {
                    ViewBag.Error = $"Cannot change Table Number. Order is already on hold against table: {tblOld.TableNumber}.";
                    return View(table);
                }
            }

            table.CreatedOn = tblOld.CreatedOn;
            table.CreatedBy = tblOld.CreatedBy;
            table.ModifiedOn = DateTime.Now;
            table.ModifiedBy = Session["Username"]?.ToString();
            table.IsAvailable = Request.Form["IsAvailable"] == "1";

            db.Entry(table).State = EntityState.Modified;
            db.SaveChanges();

            TempData["Success"] = "Successfully updated table number: " + table.TableNumber;
            return RedirectToAction("ManageTables");
        }











        //================================================== Delete multiple orders ===================================================

        [HttpPost]
        public ActionResult DeleteMultiple(List<int> ids)
        {
            try
            {
                if (ids != null && ids.Any())
                {
                    var tableNumbersToDelete = db.Tables
                                                 .Where(t => ids.Contains(t.TableID))
                                                 .Select(t => t.TableNumber)
                                                 .ToList();

                    var tablesInUse = db.Order_Master
                                        .Where(o => o.OrderStatus == "On Hold" && tableNumbersToDelete.Contains(o.TableNo))
                                        .Select(o => o.TableNo)
                                        .Distinct()
                                        .ToList();

                    if (tablesInUse.Any())
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Cannot delete. The following tables have 'On Hold' orders: {string.Join(", ", tablesInUse)}"
                        });
                    }

                    var recordsToDelete = db.Tables.Where(t => ids.Contains(t.TableID)).ToList();
                    db.Tables.RemoveRange(recordsToDelete);
                    db.SaveChanges();

                    return Json(new { success = true, message = "Selected tables deleted successfully." });
                }

                return Json(new { success = false, message = "No tables selected for deletion." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }




    }
}
