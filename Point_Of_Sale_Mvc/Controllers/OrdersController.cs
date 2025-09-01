using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Point_Of_Sale_Mvc.Models;
using System.Threading.Tasks;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System.Net;
using System.Data.Entity;

namespace Point_Of_Sale_Mvc.Controllers
{
    public class OrdersController : Controller
    {
        private POSEntities db = new POSEntities();





        //============================== View Orders List ================================
        public ActionResult OrderList()
        {
            if (Session["Username"] != null)
            {
                string username = Session["Username"].ToString();
                ViewBag.Role = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();
                return View(db.Order_Master.ToList());
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }






        //============================== Generate Auto Order No ================================
        public string InvoiceID(string FormType)
        {
            DateTime CurrentDate = DateTime.Now.Date;
            string year = CurrentDate.ToString("yy");
            string month = CurrentDate.Month.ToString();
            if (month.Length == 1)
            {
                month = "0" + month;
            }
            string LastNo = db.Order_Master.Where(x => x.CreatedOn.Value.Year + x.CreatedOn.Value.Month == CurrentDate.Year + CurrentDate.Month).Select(x => x.OrderID).Max();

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

        //======================================= Display Next Order ID ============================================
        public string NewInvoiceID(string FormType)
        {
            DateTime CurrentDate = DateTime.Now.Date;
            string year = CurrentDate.ToString("yy");
            string month = CurrentDate.Month.ToString("00");

            string prefix = FormType + "-" + year + month;

            var lastInvoice = db.Order_Master
                .Where(x => x.OrderID.StartsWith(prefix))
                .OrderByDescending(x => x.OrderID)
                .Select(x => x.OrderID)
                .FirstOrDefault();

            if (lastInvoice != null)
            {
                int lastNumber = int.Parse(lastInvoice.Substring(prefix.Length));
                int newNumber = lastNumber + 1;
                return prefix + newNumber.ToString("00000");
            }
            else
            {
                return prefix + "00001";
            }
        }















        //============================== POS View ================================
        public ActionResult POS()
        {

            if (Session["Username"] != null)
            {
                string username = Session["Username"].ToString();

                var userRole = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

                ViewBags();

                string nextInvoiceID = NewInvoiceID("INV");
                ViewBag.InvoiceID = nextInvoiceID;

                return View();

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }



        [HttpPost]
        public ActionResult POS(Order_Master Order_Master, List<Order_Detail> order_Details, string holdOrderButton)
        {
            if (Order_Master != null)
            {
                if (holdOrderButton == "Hold Order")
                {

                    Order_Master.OrderID = InvoiceID("INV");
                    Order_Master.OrderStatus = "On Hold";
                    Order_Master.OrderDate = DateTime.Now.Date;
                    Order_Master.CreatedOn = DateTime.Now;
                    Order_Master.CreatedBy = Session["Username"].ToString();
                    Order_Master.PCName = Environment.MachineName;

                    db.Order_Master.Add(Order_Master);

                    if (order_Details != null && order_Details.Any())
                    {
                        foreach (var detail in order_Details)
                        {
                            detail.OrderID = Order_Master.OrderID;
                            detail.CreatedOn = DateTime.Now;
                            detail.CreatedBy = Session["Username"].ToString();
                            db.Order_Detail.Add(detail);
                        }

                        db.SaveChanges();
                        TempData["Success"] = "Order Holded.";
                        return RedirectToAction("OrderList", "Orders");
                    }
                    else
                    {
                        TempData["Error"] = "Please select one or more items to hold.";
                        return RedirectToAction("POS");
                    }
                }



                // CONFIRMED ORDER
                else
                {
                    Order_Master.OrderID = InvoiceID("INV");
                    Order_Master.OrderStatus = "Completed";
                    Order_Master.OrderDate = DateTime.Now.Date;
                    Order_Master.CreatedOn = DateTime.Now;
                    Order_Master.CreatedBy = Session["Username"].ToString();
                    Order_Master.PCName = Environment.MachineName;

                    db.Order_Master.Add(Order_Master);

                    foreach (var detail in order_Details)
                    {
                        detail.OrderID = Order_Master.OrderID;
                        detail.CreatedOn = DateTime.Now;
                        detail.CreatedBy = Session["Username"].ToString();

                        db.Order_Detail.Add(detail);
                    }

                    db.SaveChanges();

                    ViewBags();

                    return RedirectToAction("PrintReceipt", "Orders", new { id = Order_Master.OrderID });
                }
            }

            ViewBags();

            return RedirectToAction("OrderList", "Orders");
        }



        private void ViewBags()
        {
            ViewBag.Items = db.Items.Where(x => x.IsActive == true).ToList().OrderBy(x => x.ItemName);
            ViewBag.TransID = db.Order_Master.Select(x => x.OrderID).FirstOrDefault();
            ViewBag.Category = db.Categories.Where(x => x.CategoryName != "").ToList().OrderBy(x => x.CategoryName);
            ViewBag.Table = db.Tables.Where(x => x.IsAvailable == true).ToList().OrderBy(x => x.TableNumber);
        }










        [HttpPost]
        public JsonResult IsTableOnHold(string tableNo)
        {
            bool isOnHold = db.Order_Master.Any(o => o.TableNo == tableNo && o.OrderStatus == "On Hold");
            return Json(new { isOnHold = isOnHold });
        }












        //============================== Edit POS  ================================
        public ActionResult EditPOS(string id)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            string username = Session["Username"].ToString();
            var userRole = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

            var order = db.Order_Master.Include("Order_Detail").FirstOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            ViewBag.InvoiceID = order.OrderID;
            ViewBags();

            return View(order);
        }




        [HttpPost]
        public ActionResult EditPOS(Order_Master Order_Master, List<Order_Detail> order_Details, string holdOrderButton, decimal? Cash_Tendered)
        {
            if (Session["Username"] == null)
            {
                return RedirectToAction("Login", "Users");
            }

            string username = Session["Username"].ToString();
            var userRole = db.Users.Where(x => x.Username == username).Select(x => x.Role).FirstOrDefault();

            if (Order_Master != null)
            {
                if (holdOrderButton == "Hold Order")
                {
                    var existingOrder = db.Order_Master.Include("Order_Detail").FirstOrDefault(o => o.OrderID == Order_Master.OrderID);
                    if (existingOrder == null)
                    {
                        return HttpNotFound();
                    }

                    existingOrder.OrderStatus = "On Hold";
                    existingOrder.ModifiedOn = DateTime.Now;
                    existingOrder.ModifiedBy = username;

                    UpdateOrderDetails(existingOrder, order_Details);

                    RecalculateOrderMasterTotals(existingOrder, order_Details, Cash_Tendered);

                    db.SaveChanges();

                    TempData["Success"] = "Order updated and put on hold.";
                    return RedirectToAction("OrderList", "Orders");
                }
                else
                {
                    var existingOrder = db.Order_Master.Include("Order_Detail").FirstOrDefault(o => o.OrderID == Order_Master.OrderID);
                    if (existingOrder == null)
                    {
                        return HttpNotFound();
                    }

                    existingOrder.Cash_Tendered = Order_Master.Cash_Tendered;
                    existingOrder.Cash_Change = Order_Master.Cash_Change;
                    existingOrder.OrderStatus = "Completed";
                    existingOrder.ModifiedOn = DateTime.Now;
                    existingOrder.ModifiedBy = username;

                    UpdateOrderDetails(existingOrder, order_Details);

                    RecalculateOrderMasterTotals(existingOrder, order_Details, Cash_Tendered);

                    db.SaveChanges();

                    TempData["Success"] = "Order updated and completed.";
                    return RedirectToAction("PrintReceipt", "Orders", new { id = Order_Master.OrderID });
                }
            }

            ViewBags();
            return RedirectToAction("OrderList", "Orders");
        }



        private void UpdateOrderDetails(Order_Master existingOrder, List<Order_Detail> order_Details)
        {
            if (order_Details != null && order_Details.Any())
            {
                var existingDetailIDs = order_Details
                    .Where(x => x.Order_Detail_ID > 0)
                    .Select(x => x.Order_Detail_ID)
                    .ToList();

                var detailsToRemove = existingOrder.Order_Detail
                    .Where(d => !existingDetailIDs.Contains(d.Order_Detail_ID))
                    .ToList();

                foreach (var detail in detailsToRemove)
                {
                    db.Entry(detail).State = EntityState.Deleted;
                }

                foreach (var detail in order_Details)
                {
                    int? qty = detail.Quantity <= 0 ? 1 : detail.Quantity;
                    decimal? price = detail.UnitPrice <= 0 ? 0 : detail.UnitPrice;

                    if (detail.Order_Detail_ID > 0)
                    {
                        var existingDetail = existingOrder.Order_Detail.FirstOrDefault(d => d.Order_Detail_ID == detail.Order_Detail_ID);
                        if (existingDetail != null)
                        {
                            existingDetail.Quantity = qty;
                            existingDetail.UnitPrice = price;
                            existingDetail.TotalPrice = qty * price;
                        }
                    }
                    else
                    {
                        detail.Quantity = qty;
                        detail.UnitPrice = price;
                        detail.TotalPrice = qty * price;
                        detail.CreatedOn = DateTime.Now;
                        detail.CreatedBy = existingOrder.CreatedBy;
                        existingOrder.Order_Detail.Add(detail);
                    }
                }
            }
        }




        private void RecalculateOrderMasterTotals(Order_Master order, List<Order_Detail> orderDetails, decimal? cashTendered)
        {
            var validDetails = orderDetails.Where(d => d.Quantity > 0 && d.UnitPrice >= 0).ToList();

            decimal? subtotal = validDetails.Sum(d => d.Quantity * d.UnitPrice);
            decimal? discount = order.Discount ?? 0;
            decimal? tax = order.Tax ?? 0;
            decimal? deliveryCharges = order.DeliveryCharges ?? 0;
            decimal? serviceCharges = order.ServiceCharges ?? 0;

            decimal? discountAmount = subtotal * discount / 100;
            decimal? taxAmount = subtotal * tax / 100;
            decimal? total = (subtotal - discountAmount) + taxAmount + deliveryCharges + serviceCharges;

            order.SubTotal = subtotal;
            order.Disc_Amount = discountAmount;
            order.Tax_Amount = taxAmount;
            order.InvoiceTotal = total;

            order.Cash_Tendered = cashTendered ?? 0;
            order.Cash_Change = (cashTendered ?? 0) - total;
        }



















        [HttpPost]
        public JsonResult CancelOrder(string orderId, string cancelReason)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(orderId) || string.IsNullOrWhiteSpace(cancelReason))
                {
                    return Json(new { success = false, message = "Order ID and reason are required." });
                }

                var order = db.Order_Master.FirstOrDefault(o => o.OrderID == orderId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found." });
                }

                order.OrderStatus = "Cancelled";
                order.Cancel_Reason = cancelReason;
                order.ModifiedOn = DateTime.Now;
                order.ModifiedBy = Session["Username"]?.ToString();

                db.SaveChanges();

                return Json(new { success = true, message = "Order cancelled successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

























        //================================================== Order Type ===================================================
        public ActionResult OrderType()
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















        //============================== Print Receipt View ================================



        public ActionResult PrintReceipt(string id)
        {
            Order_Master Order = db.Order_Master.Find(id);
            if (Order == null)
            {
                return HttpNotFound();
            }

            return View(Order);
        }











        //================================================== Delete multiple orders ===================================================

        [HttpPost]
        public ActionResult DeleteMultiple(List<string> ids)
        {
            try
            {
                if (ids != null && ids.Any())
                {
                    var recordsToDelete = db.Order_Master.Where(w => ids.Contains(w.OrderID)).ToList();

                    db.Order_Master.RemoveRange(recordsToDelete);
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
