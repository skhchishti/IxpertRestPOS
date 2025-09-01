using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Point_Of_Sale_Mvc.Models;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class CategoryController : Controller
    {
        private POSEntities db = new POSEntities();

        private string var_DocumentName = "Chart Of Account(s)";
        private string var_DocumentTitle = "Chart Of Account(s)";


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








        //================================================= SET REPLY MODE ====================================================
        [HttpPost]
        public JsonResult SetReplyMode(ModeRequest request)
        {
            if (request != null && !string.IsNullOrEmpty(request.Mode))
            {
                TempData["reply"] = request.Mode;
                return Json(new { success = true, message = "Reply mode set successfully" });
            }
            return Json(new { success = false, message = "Invalid reply mode" });
        }

        public class ModeRequest
        {
            public string Mode { get; set; }
        }
        //================================================= SET REPLY MODE ====================================================







        public ActionResult Category()
        {
            string doc = var_DocumentName;

            ViewBag.DocumentTitle = var_DocumentTitle;

            return View();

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
                int JobNo = Convert.ToInt32(LastNo.Substring(LastNo.Length - 5));
                int NewNo = 1 + JobNo;

                return FormType + "-" + year + month + NewNo.ToString("00000");
            }
            else
            {
                return FormType + "-" + year + month + "00001";
            }
        }








        //================================================= GET MAX ID ====================================================
        public JsonResult Get_Max_ID()
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["POSEntities"].ConnectionString;
                string query = "SELECT ISNULL(MAX(CategoryID), 0) AS CategoryID FROM Categories";

                long maxID = 1;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            maxID = Convert.ToInt64(result) + 1;
                        }
                    }
                }

                return Json(new { success = true, MaxID = maxID }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred.", error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //================================================= GET MAX ID ====================================================









        //================================================= EDIT ====================================================
        public JsonResult Edit(string id)
        {
            var ResultSet = db.Categories.Where(x => x.CategoryID == id).FirstOrDefault();

            if (ResultSet != null)
            {
                return Json(new
                {
                    ResultSet.CategoryID,
                    ResultSet.CategoryName,
                    ResultSet.Description,
                    ResultSet.CreatedOn,
                    ResultSet.CreatedBy,
                    ResultSet.ModifiedBy,
                    ResultSet.ModifiedOn
                });
            }
            return Json(new { success = false, message = "Error Editing" });
        }
        //================================================= EDIT ====================================================













        //================================================= SAVE BUTTON ====================================================
        [HttpPost]
        public JsonResult Save(Category category, HttpPostedFileBase file)
        {
            string reply = TempData["reply"] as string ?? "newrecord";

            if (string.IsNullOrEmpty(category.Description))
            {
                return Json(new { success = false, message = "Description is required." });
            }

            if (reply == "newrecord")
            {
                category.Icon = file != null ? FileConverter(file) : null;
                category.CreatedOn = DateTime.Now;
                category.CreatedBy = Session["Username"].ToString();

                db.Categories.Add(category);
                db.SaveChanges();

                return Json(new { success = true, message = "Record Added Successfully" });
            }
            else if (reply == "edit")
            {
                var ResultSet = db.Categories.Find(category.CategoryID);
                if (ResultSet != null)
                {
                    ResultSet.CategoryName = category.Description;
                    ResultSet.Description = category.Description;
                    ResultSet.CreatedOn = ResultSet.CreatedOn;
                    ResultSet.CreatedBy = ResultSet.CreatedBy;
                    ResultSet.ModifiedOn = DateTime.Now;
                    ResultSet.ModifiedBy = Session["Username"].ToString();

                    if (file != null)
                    {
                        ResultSet.Icon = FileConverter(file);
                    }
                    else if (ResultSet.Icon == null && category.Icon != null)
                    {
                        ResultSet.Icon = category.Icon;
                    }

                    db.SaveChanges();

                    return Json(new { success = true, message = "Record Updated Successfully" });
                }

                return Json(new { success = false, message = "Record Not Found." });
            }

            return Json(new { success = false, message = "Invalid Reply Mode." });
        }

        //================================================= SAVE BUTTON ====================================================












        //================================================= DELETE ====================================================
        [HttpPost]
        public ActionResult Delete(string id)
        {
            try
            {
                if (id == null)
                {
                    return Json(new { success = false, message = "Invalid Record(s) ID." });
                }

                var ResultSet = db.Categories.Where(x => x.CategoryID == id).FirstOrDefault();
                if (ResultSet == null)
                {
                    return Json(new { success = false, message = "Record(s) not found." });
                }

                db.Categories.Remove(ResultSet);
                db.SaveChanges();

                return Json(new { success = true, message = "Record(s) Deleted Successfully." });
            }
            catch (DbUpdateException dbEx)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to delete the Record(s). This record may be linked to other data.",
                    error = dbEx.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "An unexpected error occurred while deleting the Record(s).",
                    error = ex.Message
                });
            }
        }
        //================================================= DELETE ====================================================
    }
}
