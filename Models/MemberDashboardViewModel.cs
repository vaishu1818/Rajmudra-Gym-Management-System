using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Rajmudra.Models
{
    public class MemberDashboardViewModel
    {
        public Member Member { get; set; }

        public Trainer Trainer { get; set; }

        public List<Attendance> Attendances { get; set; }

        public DietPlan DietPlan { get; set; }

        // Attendance statistics
        public int TotalAttendance { get; set; }

        public int PresentDays { get; set; }

        public int AbsentDays { get; set; }

        public double AttendancePercentage { get; set; }

        // Attendance chart
        public List<string> AttendanceDates { get; set; }

        public List<int> AttendanceValues { get; set; }

        // Membership
        public int DaysRemaining { get; set; }

        public bool IsMembershipActive { get; set; }
    }
}