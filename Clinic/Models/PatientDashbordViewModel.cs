using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Clinic.Models
{
    public class PatientDashboardViewModel
    {
        public string PatientFirstName { get; set; }
        public AppointmentViewModel NextAppointment { get; set; }
        public int UpcomingCount { get; set; }
        public int PastCount { get; set; }
        public List<AppointmentViewModel> RecentAppointments { get; set; }
    }
}