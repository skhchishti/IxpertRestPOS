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
    public class UsersController : Controller
    {
        private POSEntities db = new POSEntities();

        public ActionResult Access()
        {
            return View();
        }

        //============================== Register View =========================
        public ActionResult Register()
        {
            return View();
        }

        //============================== Register Action ================================
        [HttpPost]
        public ActionResult Register(User user)
        {
            if (db.Users.Where(x => x.Username == user.Username).Count() > 0)
            {
                TempData["Error"] = "Username already exists";
                return RedirectToAction("ManageUsers", "Users");
            }
            else
            {
                user.RegistrationDateTime = DateTime.Now;
                user.Active = 1;

                db.Users.Add(user);
                db.SaveChanges();
                TempData["Success"] = "User registered successfully.";

                return RedirectToAction("ManageUsers", "Users");
            }
        }

        //============================== Login View ================================
        public ActionResult Login()
        {
            ViewBag.Users = db.Users.Where(x => x.Active == 1).ToList();
            return View();
        }

        ////============================== Login Action for ROLE based USername ================================
        //[HttpPost]
        //public ActionResult Login(string username, string password)
        //{
        //    User user = db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);

        //    if (db.Users.Where(x => x.Username == username && x.Password == password).Count() > 0)
        //    {

        //        Session["FName"] = user.FirstName;
        //        Session["LName"] = user.LastName;
        //        Session["Username"] = user.Username;
        //        Session["Role"] = user.Role;
        //        Session["Email"] = user.Email;
        //        Session["userID"] = user.UserID;

        //        return RedirectToAction("Index", "Home");
        //    }
        //    else
        //    {
        //        ViewBag.Error = "Username or Password is incorrect.";
        //    }

        //    ViewBag.Users = db.Users.Where(x => x.Username != "").ToList();
        //    return View();
        //}


        //============================== Login Action for Email ================================
        [HttpPost]
        public ActionResult Login(string email, string password, string userName)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email and Password are required.";
                return View(email);
            }

            var user = db.Users.FirstOrDefault(x => x.Username == userName && x.Password == password);

            if (user != null)
            {
                Session["FName"] = user.FirstName;
                Session["LName"] = user.LastName;
                Session["Username"] = user.Username;
                Session["Role"] = user.Role;
                Session["Email"] = user.Email;
                Session["UserID"] = user.UserID;

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }

        //============================== List of Users ================================
        public ActionResult ManageUsers()
        {
            if (Session["Username"] != null)
            {
                string role = Session["Role"].ToString();

                if (role == "Admin")
               {
                    return View();
                }
                else
                {
                    TempData["Error"] = "You are not allowed to access user management.";
                    return RedirectToAction("Index", "Home");
                }

            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }

        //public ActionResult Profile(decimal? id)
        //{
        //    if (id == null)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }
        //    User user = db.Users.Find(id);
        //    if (user == null)
        //    {
        //        return HttpNotFound();
        //    }
        //    return View(user);
        //}
        public ActionResult EditUser(decimal id)
        {
            if (Session["Username"] != null)
            {
                User user = db.Users.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                return View(user);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }


        [HttpPost]
        public ActionResult EditUser(User user)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(x => x.Username == user.Username && x.UserID != user.UserID))
                {
                    ViewBag.Error = "Username already exists.";
                    return View(user);
                }

                User userOld = db.Users.Where(x => x.UserID == user.UserID).AsNoTracking().FirstOrDefault();
                user.RegistrationDateTime = userOld.RegistrationDateTime;
                user.FirstName = userOld.FirstName;
                user.LastName = userOld.LastName;
                user.Email = userOld.Email;
                user.Role = userOld.Role;
                user.Active = userOld.Active;
                user.LastModifiedBy = Session["Username"].ToString();
                user.LastModifiedOn = DateTime.Now;

                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();

                TempData["Success"] = "Changes saved successfully.";
                return RedirectToAction("ManageUsers", "Users", new { id = user.UserID });

            }

            return View(user);
        }

        //============================== Logout Action ================================
        public ActionResult Logout()
        {
            Session.Abandon();
            Session.RemoveAll();
            Session.Clear();

            return RedirectToAction("Login", "Users");
        }








        public ActionResult DeleteUser(decimal id)
        {
            if (Session["Username"] != null)
            {
                User user = db.Users.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                return View(user);
            }
            else
            {
                return RedirectToAction("Login", "Users");
            }
        }




        //============================== Delete User ================================
        [HttpPost]
        public ActionResult DeleteUser(string username)
        {
            if (Session["Username"] != null)
            {
                string loggedInUsername = Session["Username"].ToString();

                var loggedInUser = db.Users.FirstOrDefault(x => x.Username == loggedInUsername);

                if (loggedInUser != null && loggedInUser.Role == "Admin")
                {
                    if (loggedInUsername.Equals(username, StringComparison.OrdinalIgnoreCase))
                    {
                        return Json(new { success = false, message = "You cannot delete your own account!" });
                    }

                    var userToDelete = db.Users.FirstOrDefault(x => x.Username == username);
                    if (userToDelete != null)
                    {
                        db.Users.Remove(userToDelete);
                        db.SaveChanges();
                        return Json(new { success = true });
                    }
                    else
                    {
                        return Json(new { success = false, message = "User not found." });
                    }
                }
                else
                {
                    return Json(new { success = false, message = "You don't have permission to delete users." });
                }
            }

            return Json(new { success = false, message = "You must be logged in to perform this action." });
        }




        [HttpPost]
        public ActionResult DeleteMultiple(List<int> ids)
        {

            foreach (var id in ids)
            {
                var user = db.Users.Find(id);
                if (user != null)
                {
                    db.Users.Remove(user);
                }
            }
            db.SaveChanges();

            return Json(new { success = true, message = "Selected records deleted successfully." });
        }
    }
}
