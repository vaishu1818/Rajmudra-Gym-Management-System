using Rajmudra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Rajmudra.Controllers
{
    public class AdminController : Controller
    {
        //public ActionResult Dashboard()
        //{

        //    if (Session["AdminId"] == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

            //    return View();
            //}
        private GymDBEntities db = new GymDBEntities();


        // ==========================================
        // ADMIN DASHBOARD
        // ==========================================

        public ActionResult Dashboard()
        {
            // Check Admin Login

            if (Session["AdminId"] == null)
            {
                return RedirectToAction("AdminLogin", "Account");
            }


            // ==========================================
            // MEMBERS
            // ==========================================

            var members = db.Members.ToList();

            int totalMembers = members.Count;


            // Active members

            int activeMembers = members.Count(x =>
                x.ExpiryDate.HasValue &&
                x.ExpiryDate.Value.Date >= DateTime.Today);


            // Expired members

            int expiredMembers = members.Count(x =>
                x.ExpiryDate.HasValue &&
                x.ExpiryDate.Value.Date < DateTime.Today);


            // Memberships expiring within 7 days

            int expiringMembers = members.Count(x =>
                x.ExpiryDate.HasValue &&
                x.ExpiryDate.Value.Date >= DateTime.Today &&
                x.ExpiryDate.Value.Date <= DateTime.Today.AddDays(7));


            // ==========================================
            // TRAINERS
            // ==========================================

            int totalTrainers = db.Trainers.Count();


            var trainers = db.Trainers
                .OrderBy(x => x.TrainerName)
                .ToList();


            // ==========================================
            // ATTENDANCE
            // ==========================================

            var attendances = db.Attendances
                .OrderBy(x => x.AttendanceDate)
                .ToList();


            int totalAttendance = attendances.Count;


            int presentAttendance = attendances.Count(x =>
                x.Status != null &&
                x.Status.ToLower() == "present");


            int absentAttendance = attendances.Count(x =>
                x.Status != null &&
                x.Status.ToLower() == "absent");


            double attendancePercentage = 0;


            if (totalAttendance > 0)
            {
                attendancePercentage =
                    ((double)presentAttendance /
                     totalAttendance) * 100;
            }


            // ==========================================
            // ATTENDANCE CHART
            // ==========================================

            var recentAttendance = attendances
                .OrderByDescending(x => x.AttendanceDate)
                .Take(30)
                .OrderBy(x => x.AttendanceDate)
                .ToList();


            var attendanceDates = recentAttendance
                .Select(x =>
                    x.AttendanceDate.ToString("dd MMM"))
                .ToList();


            var attendanceValues = recentAttendance
                .Select(x =>
                    x.Status != null &&
                    x.Status.ToLower() == "present"
                        ? 1
                        : 0)
                .ToList();


            // ==========================================
            // RECENT MEMBERS
            // ==========================================

            var recentMembers = db.Members
                .Include("Trainer")
                .OrderByDescending(x => x.MemberId)
                .Take(6)
                .ToList();


            // ==========================================
            // CREATE VIEW MODEL
            // ==========================================

            var model = new AdminDashboardViewModel
            {
                TotalMembers = totalMembers,

                ActiveMembers = activeMembers,

                ExpiringMembers = expiringMembers,

                ExpiredMembers = expiredMembers,

                TotalTrainers = totalTrainers,

                TotalAttendance = totalAttendance,

                PresentAttendance = presentAttendance,

                AbsentAttendance = absentAttendance,

                AttendancePercentage =
                    Math.Round(attendancePercentage, 1),

                RecentMembers = recentMembers,

                Trainers = trainers,

                AttendanceDates = attendanceDates,

                AttendanceValues = attendanceValues
            };


            return View(model);
        }


        // ==========================================
        // ADMIN LOGOUT
        // ==========================================

        public ActionResult Logout()
        {
            Session.Clear();

            return RedirectToAction("AdminLogin", "Account");
        }


        // ==========================================
        // DISPOSE
        // ==========================================

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}