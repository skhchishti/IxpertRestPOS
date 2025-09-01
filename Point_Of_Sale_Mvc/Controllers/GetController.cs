using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Point_Of_Sale_Mvc.Models;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class GetController : Controller
    {
        private POSEntities db = new POSEntities();









        ////============================== Transactions Master Read for Kendo Grid ================================
        //public ActionResult TransMaster_Read([DataSourceRequest]DataSourceRequest request)
        //{
        //    IQueryable<Transaction_Master> transaction_Masters = db.Transaction_Master.OrderByDescending(s => s.TransactionDate);
        //    DataSourceResult result = transaction_Masters.ToDataSourceResult(request, s => new
        //    {
        //        TransactionID = s.TransactionID,
        //        TransactionDate = s.TransactionDate,
        //        CustomerName = s.CustomerName,
        //        SubTotal = s.SubTotal,
        //        Discount = s.Discount,
        //        TransactionTotal = s.TransactionTotal,
        //        TransactionStatus = s.TransactionStatus,
        //        PaymentMethod = s.PaymentMethod
        //    });

        //    return Json(result);
        //}


        //public ActionResult TransView_Read([DataSourceRequest]DataSourceRequest request, string transactionId)
        //{
        //    IQueryable<Transactions_View> transactions_Views = db.Transactions_View.Where(x => x.TransactionID == transactionId).OrderByDescending(s => s.TransactionDate);
        //    DataSourceResult result = transactions_Views.ToDataSourceResult(request, s => new
        //    {
        //        ItemName = s.ItemName,
        //        UnitPrice = s.UnitPrice,
        //        Quantity = s.Quantity,
        //        TotalPrice = s.TotalPrice,
        //        Image = s.Image
        //    });

        //    return Json(result);
        //}




        //[HttpGet]
        //public async Task<FileContentResult> GetImage(string id)
        //{
        //    Byte[] result = await db.Orders_View.Where(x => x.OrderID == id).Select(s => s.Image).FirstOrDefaultAsync();

        //    return File(result, "data: image/png; base64");
        //}








        //============================== Categories for Kendo Grid ================================
        public JsonResult Categories_Read([DataSourceRequest]DataSourceRequest request)
        {
            IQueryable<Category> categories = db.Categories.OrderBy(s => s.CategoryName);
            DataSourceResult result = categories.ToDataSourceResult(request, s => new
            {
                CategoryID = s.CategoryID,
                CategoryName = s.CategoryName,
                Description = s.Description,
                CreatedBy = s.CreatedBy,
                CreatedOn = s.CreatedOn
            });

            return Json(result);
        }


        //=============================================== Web Applications Kendo Grid =================================================
        public async Task<ActionResult> Items_View_Read([DataSourceRequest] DataSourceRequest request)
        {
            DataSourceResult result = await db.Category_wise_Items_View.ToDataSourceResultAsync(request);
            return Json(result, JsonRequestBehavior.AllowGet);
        }






        //============================== Items for Kendo Grid ================================
        public JsonResult Items_Read([DataSourceRequest]DataSourceRequest request)
        {
            IQueryable<Category_wise_Items_View> items = db.Category_wise_Items_View.OrderBy(s => s.ItemName);
            DataSourceResult result = items.ToDataSourceResult(request, s => new
            {
                CategoryID = s.CategoryID,
                CategoryName = s.CategoryName,
                ItemID = s.ItemID,
                ItemName = s.ItemName,
                UnitPrice = s.UnitPrice,
                StockQuantity = s.StockQuantity,
                CreatedOn = s.CreatedOn,
                CreatedBy = s.CreatedBy,
                IsActive = s.IsActive,
                Description = s.Description
            });

            return Json(result);
        }








        //============================== Stock for Kendo Grid ================================
        public JsonResult Stocks_Read([DataSourceRequest]DataSourceRequest request)
        {
            IQueryable<Items_Stock_View> stocks = db.Items_Stock_View.OrderBy(s => s.StockID);
            DataSourceResult result = stocks.ToDataSourceResult(request, s => new
            {
                StockID = s.StockID,
                ItemName = s.ItemName,
                SupplierName = s.SupplierName,
                CategoryName = s.CategoryName,
                UnitPrice = s.UnitPrice,
                StockQuantity = s.StockQuantity,
                PurchasedBy = s.PurchasedBy,
                PurchaseDate = s.PurchaseDate
            });

            return Json(result);
        }








        //============================== Supplier for Kendo Grid ================================
        public JsonResult Supplier_Read([DataSourceRequest]DataSourceRequest request)
        {
            IQueryable<Supplier> suppliers = db.Suppliers.OrderBy(s => s.SupplierID);
            DataSourceResult result = suppliers.ToDataSourceResult(request, s => new
            {
                SupplierID = s.SupplierID,
                SupplierName = s.SupplierName,
                CompanyName = s.CompanyName,
                Address = s.Address,
                Phone = s.Phone,
                Email = s.Email,
                City = s.City,
                Country = s.Country,
                CreatedDateTime = s.CreatedDateTime,
                CreatedBy = s.CreatedBy
            });

            return Json(result);
        }











        public JsonResult Orders_Read([DataSourceRequest]DataSourceRequest request, string orderStatus)
        {
            var orders = db.Order_Master.Select(order => new
            {
                order.OrderID,
                order.OrderDate,
                order.OrderType,
                order.TableNo,
                order.CustomerName,
                order.PaymentMethod,
                order.SubTotal,
                order.Tax_Amount,
                order.Disc_Amount,
                order.DeliveryCharges,
                order.ServiceCharges,
                order.InvoiceTotal,
                order.Cash_Tendered,
                order.Cash_Change,
                order.OrderStatus,
                order.CreatedOn,
                order.CreatedBy
            });

            if (!string.IsNullOrEmpty(orderStatus) && orderStatus != "All")
            {
                orders = orders.Where(o => o.OrderStatus == orderStatus);
            }

            var result = orders.ToDataSourceResult(request);
            return Json(result, JsonRequestBehavior.AllowGet);
        }










        //============================== Items View for Kendo Grid ================================
        //public ActionResult Items_View_Read([DataSourceRequest]DataSourceRequest request)
        //{
        //    IQueryable<Category_wise_Items_View> items = db.Category_wise_Items_View.OrderBy(s => s.ItemName);
        //    DataSourceResult result = items.ToDataSourceResult(request, s => new
        //    {
        //        ItemID = s.ItemID,
        //        ItemName = s.ItemName,
        //        UnitPrice = s.UnitPrice,
        //        StockQuantity = s.StockQuantity,
        //        Description = s.Description,
        //        CategoryID = s.CategoryID,
        //        CategoryName = s.CategoryName,
        //    });

        //    return Json(result);
        //}










        //============================== Users for Kendo Grid ================================
        public ActionResult Users_Read([DataSourceRequest]DataSourceRequest request)
        {
            IQueryable<User> users = db.Users.OrderBy(s => s.UserID);
            DataSourceResult result = users.ToDataSourceResult(request, s => new
            {
                UserID = s.UserID,
                FirstName = s.FirstName,
                LastName = s.LastName,
                Email = s.Email,
                Username = s.Username,
                Password = s.Password,
                Role = s.Role
            });

            return Json(result);
        }











        public JsonResult TablesRead([DataSourceRequest]DataSourceRequest request)
        {
            var table = db.Tables.Select(tbl => new
            {
                tbl.TableID,
                tbl.TableNumber,
                tbl.SeatingCapacity,
                tbl.Location,
                tbl.IsAvailable,
                tbl.CreatedOn,
                tbl.CreatedBy
            });


            var result = table.ToDataSourceResult(request);
            return Json(result, JsonRequestBehavior.AllowGet);
        }













        //******************* Get Items for Kendo Dropdown ************************
        public async Task<JsonResult> Get_Items()
        {
            var result = await db.Items.Select(s => new { s.ItemID, s.ItemName }).OrderBy(x => x.ItemID).ToListAsync();

            return Json(result, JsonRequestBehavior.AllowGet);
        }









        //============================== Check Login Username ================================
        public JsonResult CheckUsernameExists(string username)
        {
            bool usernameExists = db.Users.Any(u => u.Username == username);
            return Json(new { usernameExists }, JsonRequestBehavior.AllowGet);
        }

    }
}