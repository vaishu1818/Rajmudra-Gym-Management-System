using Rajmudra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Rajmudra.Controllers
{
    public class AccountController : Controller
    {
        //    public ActionResult Login()
        //    {
        //        return View();
        //    }

        //    public ActionResult Register()
        //    {
        //        return View();
        //    }
        //    [HttpPost]
        //    public ActionResult Login(Login model)
        //    {
        //        if (!ModelState.IsValid)
        //            return View(model);

        //        using (GymDBEntities db = new GymDBEntities())
        //        {
        //            var admin = db.Admins
        //                .FirstOrDefault(x =>
        //                    x.Email == model.Email &&
        //                    x.Password == model.Password);

        //            if (admin != null)
        //            {
        //                Session["AdminId"] = admin.AdminId;
        //                Session["AdminName"] = admin.FullName;

        //                return RedirectToAction("Dashboard", "Admin");
        //            }

        //            var member = db.Members
        //                .FirstOrDefault(x =>
        //                    x.Email == model.Email &&
        //                    x.Password == model.Password);

        //            if (member != null)
        //            {
        //                Session["MemberId"] = member.MemberId;
        //                Session["MemberName"] = member.FullName;

        //                return RedirectToAction("Dashboard", "Member");
        //            }
        //        }

        //        ViewBag.Message = "Invalid Email or Password";
        //        return View(model);
        //    }
        //}
        // ============================
        // LOGIN - GET
        // ============================
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }


        // ============================
        // MEMBER REGISTER - GET
        // ============================
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }


        // ============================
        // MEMBER REGISTER - POST
        // ============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(
            string FullName,
            string Email,
            string Phone,
            string Password,
            string ConfirmPassword)
        {
            // Check password confirmation
            if (Password != ConfirmPassword)
            {
                ViewBag.Message = "Password and Confirm Password do not match.";
                return View();
            }


            using (GymDBEntities db = new GymDBEntities())
            {
                // Check if email already exists
                var existingMember = db.Members
                    .FirstOrDefault(x => x.Email == Email);

                if (existingMember != null)
                {
                    ViewBag.Message = "This email is already registered.";
                    return View();
                }


                // Create new member
                Member member = new Member();

                member.FullName = FullName;
                member.Email = Email;
                member.Phone = Phone;
                member.Password = Password;


                // Save member to database
                db.Members.Add(member);
                db.SaveChanges();
            }


            // Registration successful
            TempData["Success"] =
                "Registration successful! Please login.";

            return RedirectToAction("Login", "Account");
        }


        // ============================
        // LOGIN - POST
        // ============================
        [HttpPost]
        public ActionResult Login(Login model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (GymDBEntities db = new GymDBEntities())
            {
                // ============================
                // ADMIN LOGIN
                // ============================
                var admin = db.Admins
                    .FirstOrDefault(x =>
                        x.Email == model.Email &&
                        x.Password == model.Password);

                if (admin != null)
                {
                    Session["AdminId"] = admin.AdminId;
                    Session["AdminName"] = admin.FullName;

                    return RedirectToAction("Dashboard", "Admin");
                }


                // ============================
                // MEMBER LOGIN
                // ============================
                var member = db.Members
                    .FirstOrDefault(x =>
                        x.Email == model.Email &&
                        x.Password == model.Password);

                if (member != null)
                {
                    Session["MemberId"] = member.MemberId;
                    Session["MemberName"] = member.FullName;

                    return RedirectToAction("Dashboard", "Member");
                }
            }


            ViewBag.Message = "Invalid Email or Password";

            return View(model);
        }


        // ============================
        // LOGOUT
        // ============================
        public ActionResult Logout()
        {
            Session.Clear();

            return RedirectToAction("Login", "Account");
        }
    }
}