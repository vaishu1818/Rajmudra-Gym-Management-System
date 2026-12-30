using Rajmudra.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Web.Mvc;

namespace Rajmudra.Controllers
{
    public class MemberController : Controller
    {
        //public ActionResult Dashboard()
        //{
        //    if (Session["MemberId"] == null)
        //    {
        //        return RedirectToAction("MemberLogin", "Account");
        //    }

        //    int memberId = (int)Session["MemberId"];

        //    using (GymDBEntities db = new GymDBEntities())
        //    {
        //        var member = db.Members
        //            .Include("Trainer")
        //            .FirstOrDefault(x => x.MemberId == memberId);

        //        if (member == null)
        //        {
        //            Session.Clear();
        //            return RedirectToAction("MemberLogin", "Account");
        //        }

        //        return View(member);
        //    }
        private GymDBEntities db = new GymDBEntities();

        // ==========================================
        // MEMBER DASHBOARD
        // ==========================================
        public ActionResult Dashboard()
        {
            // Check Member Login
            if (Session["MemberId"] == null)
            {
                return RedirectToAction("MemberLogin", "Account");
            }

            int memberId = Convert.ToInt32(Session["MemberId"]);

            // Get logged-in member
            var member = db.Members
                .Include("Trainer")
                .FirstOrDefault(x => x.MemberId == memberId);

            if (member == null)
            {
                Session.Clear();
                return RedirectToAction("MemberLogin", "Account");
            }

            // ==========================================
            // ATTENDANCE
            // ==========================================

            var attendances = db.Attendances
                .Where(x => x.MemberId == memberId)
                .OrderBy(x => x.AttendanceDate)
                .ToList();

            int totalAttendance = attendances.Count;

            int presentDays = attendances
                .Count(x => x.Status != null &&
                            x.Status.ToLower() == "present");

            int absentDays = attendances
                .Count(x => x.Status != null &&
                            x.Status.ToLower() == "absent");

            double attendancePercentage = 0;

            if (totalAttendance > 0)
            {
                attendancePercentage =
                    ((double)presentDays / totalAttendance) * 100;
            }

            // ==========================================
            // ATTENDANCE CHART
            // Last 30 attendance records
            // ==========================================

            var chartAttendance = attendances
                .OrderByDescending(x => x.AttendanceDate)
                .Take(30)
                .OrderBy(x => x.AttendanceDate)
                .ToList();

            var attendanceDates = chartAttendance
                .Select(x => x.AttendanceDate.ToString("dd MMM"))
                .ToList();

            var attendanceValues = chartAttendance
                .Select(x =>
                    x.Status != null &&
                    x.Status.ToLower() == "present"
                        ? 1
                        : 0)
                .ToList();

            // ==========================================
            // DIET PLAN
            // ==========================================

            var dietPlan = db.DietPlans
                .Where(x => x.MemberId == memberId)
                .OrderByDescending(x => x.DietPlanId)
                .FirstOrDefault();

            // ==========================================
            // MEMBERSHIP
            // ==========================================

            int daysRemaining = 0;
            bool isMembershipActive = false;

            if (member.ExpiryDate.HasValue)
            {
                daysRemaining =
                    (member.ExpiryDate.Value.Date - DateTime.Today).Days;

                if (daysRemaining > 0)
                {
                    isMembershipActive = true;
                }
            }

            // ==========================================
            // VIEW MODEL
            // ==========================================

            var model = new MemberDashboardViewModel
            {
                Member = member,

                Trainer = member.Trainer,

                Attendances = attendances,

                DietPlan = dietPlan,

                TotalAttendance = totalAttendance,

                PresentDays = presentDays,

                AbsentDays = absentDays,

                AttendancePercentage =
                    Math.Round(attendancePercentage, 1),

                AttendanceDates = attendanceDates,

                AttendanceValues = attendanceValues,

                DaysRemaining = daysRemaining,

                IsMembershipActive = isMembershipActive
            };

            return View(model);
        }


        // ==========================================
        // LOGOUT
        // ==========================================

        public ActionResult Logout()
        {
            Session.Clear();

            return RedirectToAction("MemberLogin", "Account");
        }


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