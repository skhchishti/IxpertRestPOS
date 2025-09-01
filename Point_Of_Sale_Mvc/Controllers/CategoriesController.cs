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
using Point_Of_Sale_Mvc.Models;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class CategoriesController : Controller
    {
        private POSEntities db = new POSEntities();



        //************************* Icon File Converter ***************************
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







        //************************* Get Product Icon from Database ***************************
        [HttpGet]
        public async Task<FileContentResult> GetImage(string id)
        {
            Byte[] result = await db.Categories.Where(x => x.CategoryID == id).Select(s => s.Icon).FirstOrDefaultAsync();

            return File(result, "data: image/png; base64");
        }














        //============================== Generate Auto CategoryID ================================
        public string CategoryID(string FormType)
        {
            DateTime CurrentDate = DateTime.Now.Date;
            string year = CurrentDate.ToString("yy");
            string month = CurrentDate.Month.ToString();
            if (month.Length == 1)
            {
                month = "0" + month;
            }
            string LastNo = db.Categories.Where(x => x.CreatedOn.Value.Year + x.CreatedOn.Value.Month == CurrentDate.Year + CurrentDate.Month).Select(x => x.CategoryID).Max();

            if (LastNo != null)
            {
                int JobNo = Convert.ToInt32(LastNo.Substring(LastNo.Length- 5));
                int NewNo = 1 + JobNo;

                return FormType + "-" + year + month + NewNo.ToString("00000");
            }
            else
            {
                return FormType + "-" + year + month + "00001";
            }
        }










        //============================== View and Create Categories ================================
        public ActionResult CategoriesList(string IP)
        {
            if (Session["Username"] != null)
            {
                string username = Session["Username"].ToString();
                ViewBag.Role = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

                return View();
            }
            else
            {
                TempData["Error"] = "User Session Timeout.";
                return RedirectToAction("Login", "Users");
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CategoriesList(Category category, HttpPostedFileBase ImageFile)
        {
            if (db.Categories.Where(x => x.CategoryName == category.CategoryName).Count() > 0)
            {
                TempData["Error"] = "Category Already Exists.";
                return RedirectToAction("CategoriesList");
            }
            else
            {
                category.Icon = FileConverter(ImageFile);
                category.CategoryID = CategoryID("CAT");
                category.CreatedOn = DateTime.Now;
                category.CreatedBy = Session["Username"].ToString();

                db.Categories.Add(category);
                db.SaveChanges();
                TempData["Success"] = "New Category Added Successfully.";
                return RedirectToAction("CategoriesList");
            }

            //return View(category);
        }














        //============================== Edit Category ================================
        public ActionResult EditCategory(string id)
        {
            if (Session["Username"] != null)
            {
                Category category = db.Categories.Find(id);
                if (category == null)
                {
                    return HttpNotFound();
                }
                return View(category);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCategory(Category category, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (db.Categories.Any(x => x.CategoryName == category.CategoryName && x.CategoryID != category.CategoryID))
                {
                    ViewBag.Error = "Category name already exists.";
                    return View(category);
                }

                Category categoryOld = db.Categories.Where(x => x.CategoryID == category.CategoryID).AsNoTracking().FirstOrDefault();

                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    category.Icon = FileConverter(ImageFile);
                    db.Categories.Add(category);
                }
                else
                {
                    category.Icon = categoryOld.Icon;
                }

                category.CreatedOn = categoryOld.CreatedOn;
                category.CreatedBy = categoryOld.CreatedBy;
                category.ModifiedOn = DateTime.Now;
                category.ModifiedBy = Session["Username"].ToString();

                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Success"] = "Category updated successfully.";
                return RedirectToAction("CategoriesList", "Categories");
            }

            return View(category);

        }




















        //============================== Delete Category ================================
        public ActionResult DeleteCategory(string id)
        {
            if (Session["Username"] != null)
            {
                Category category = db.Categories.Find(id);

                if (db.Items.Where(x => x.CategoryID == id).Count() > 0)
                {
                    ViewBag.Binded = "Cannot delete category because of items binded.";
                }
                return View(category);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }


        [HttpPost, ActionName("DeleteCategory")]
        public ActionResult DeleteConfirmed(string id)
        {
            Category category = db.Categories.Find(id);
            db.Categories.Remove(category);
            db.SaveChanges();

            TempData["Success"] = "Category deleted successfully.";
            return RedirectToAction("CategoriesList");
        }
    }
}
