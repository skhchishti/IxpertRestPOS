using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Point_Of_Sale_Mvc.Models;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class ItemsController : Controller
    {
        private POSEntities db = new POSEntities();




        //************************* Image File Converter ***************************
        public byte[] FileConverter(HttpPostedFileBase files)
        {
            if (files != null)
            {
                String FileExt = Path.GetExtension(files.FileName).ToUpper();

                if (FileExt == ".JPG" || FileExt == ".PNG" || FileExt == ".JPEG" || FileExt == ".PNG" || FileExt == ".PDF")
                {
                    Stream str = files.InputStream;
                    BinaryReader Br = new BinaryReader(str);
                    Byte[] FileDet = Br.ReadBytes((Int32)str.Length);

                    return FileDet;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }

        }







        //************************* Get Product Image from Database ***************************
        [HttpGet]
        public async Task<FileContentResult> GetImage(string id)
        {
            Byte[] result = await db.Items.Where(x => x.ItemID == id).Select(s => s.Image).FirstOrDefaultAsync();

            return File(result, "data: image/png; base64");
        }









        //============================== Generate Auto Item ID ================================
        public string ItemID(string FormType)
        {
            DateTime CurrentDate = DateTime.Now.Date;
            string year = CurrentDate.ToString("yy");
            string month = CurrentDate.Month.ToString();
            if (month.Length == 1)
            {
                month = "0" + month;
            }
            string LastNo = db.Items.Where(x => x.CreatedOn.Value.Year + x.CreatedOn.Value.Month == CurrentDate.Year + CurrentDate.Month).Select(x => x.ItemID).Max();

            if (LastNo != null)
            {
                int JobNo = Convert.ToInt32(LastNo.Substring(LastNo.Length - 5));
                int NewNo = 1 + JobNo;

                return FormType + "-" + year + month + NewNo.ToString("00000");
            }
            else
            {
                return FormType + "-" + year + month + "00001";
            }
        }

















        public ActionResult ItemList()
        {
            if (Session["Username"] != null)
            {
                string username = Session["Username"].ToString();

                var userRole = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

                ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
                ViewBag.Role = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

                return View();
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ItemList(Item item, HttpPostedFileBase ImageFile)
        {
            if (db.Items.Where(x => x.ItemName == item.ItemName && x.Size == item.Size && x.UnitPrice == item.UnitPrice).Count() > 0)
            {
                ViewBag.Error = "Same Menu Item Already Exists.";
            }
            else
            {
                item.Image = FileConverter(ImageFile);
                item.ItemID = ItemID("ITEM");
                item.Barcode = Guid.NewGuid();
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = Session["Username"].ToString();
                //item.IsActive = Request.Form["IsActive"] == "1" ? true : false;
                item.IsActive = true;



                db.Items.Add(item);
                db.SaveChanges();
                TempData["Success"] = "Menu Item Added Successfully";
                return RedirectToAction("ItemList");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", item.CategoryID);
            return View(item);

        }














        public ActionResult EditItem(string id)
        {
            if (Session["Username"] != null)
            {
                Item item = db.Items.Find(id);
                if (item == null)
                {
                    return HttpNotFound();
                }
                ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", item.CategoryID);
                return View(item);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditItem(Item item, HttpPostedFileBase ImageFile)
        {

            if (db.Items.Any(x => x.ItemName == item.ItemName && x.Size == item.Size && x.UnitPrice == item.UnitPrice && x.ItemID != item.ItemID))
            {
                ViewBag.Error = "Same Menu Item Already Exists.";
                ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", item.CategoryID);
                return View(item);
            }

            Item itemOld = db.Items.Where(x => x.ItemID == item.ItemID).AsNoTracking().FirstOrDefault();

            if (ImageFile != null && ImageFile.ContentLength > 0)
            {
                item.Image = FileConverter(ImageFile);
                db.Items.Add(item);
            }
            else
            {
                item.Image = itemOld.Image;
            }

            item.CreatedOn = itemOld.CreatedOn;
            item.CreatedBy = itemOld.CreatedBy;
            item.Barcode = itemOld.Barcode;
            item.LastModifiedOn = DateTime.Now;
            item.LastModifiedBy = Session["Username"].ToString();
            item.IsActive = Request.Form["IsActive"] == "1" ? true : false;

            db.Entry(item).State = EntityState.Modified;
            db.SaveChanges();

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", item.CategoryID);

            TempData["Success"] = "Menu Item Updated Successfully.";
            return RedirectToAction("ItemList", "Items");

        }












        public ActionResult DeleteItem(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Item item = db.Items.Find(id);
            if (item == null)
            {
                return HttpNotFound();
            }
            return View(item);
        }


        [HttpPost, ActionName("DeleteItem")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            bool isReferencedInOrders = db.Order_Detail.Any(td => td.ItemID == id);
            bool isReferencedInStock = db.Stocks.Any(s => s.ItemID == id);

            if (isReferencedInOrders || isReferencedInStock)
            {
                TempData["Error"] = "This item is used in other records and cannot be deleted.";
            }
            else
            {
                Item item = db.Items.Find(id);
                if (item != null)
                {
                    db.Items.Remove(item);
                    db.SaveChanges();
                    TempData["Success"] = "Item deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Item not found.";
                }
            }

            return RedirectToAction("ItemList");
        }












        [HttpPost]
        public ActionResult DeleteMultiple(List<string> ids)
        {
            try
            {
                if (ids != null && ids.Any())
                {
                    var recordsToDelete = db.Items.Where(w => ids.Contains(w.ItemID)).ToList();

                    db.Items.RemoveRange(recordsToDelete);
                    db.SaveChanges();

                    return Json(new { success = true, message = "Records deleted successfully" });
                }

                return Json(new { success = false, message = "No records selected for deletion" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}
