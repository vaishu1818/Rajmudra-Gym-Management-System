using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Rajmudra.Models
{
    public class AdminDashboardViewModel
    {
        // ==============================
        // BASIC COUNTS
        // ==============================

        public int TotalMembers { get; set; }

        public int ActiveMembers { get; set; }

        public int ExpiringMembers { get; set; }

        public int ExpiredMembers { get; set; }

        public int TotalTrainers { get; set; }


        // ==============================
        // ATTENDANCE
        // ==============================

        public int TotalAttendance { get; set; }

        public int PresentAttendance { get; set; }

        public int AbsentAttendance { get; set; }

        public double AttendancePercentage { get; set; }


        // ==============================
        // MEMBER LIST
        // ==============================

        public List<Member> RecentMembers { get; set; }


        // ==============================
        // TRAINER LIST
        // ==============================

        public List<Trainer> Trainers { get; set; }


        // ==============================
        // CHART DATA
        // ==============================

        public List<string> AttendanceDates { get; set; }

        public List<int> AttendanceValues { get; set; }
    }
}
