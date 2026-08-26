using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Clinic.Models
{
    public class MyAppointmentsViewModel
    {
        public List<AppointmentViewModel> Upcoming { get; set; }
        public List<AppointmentViewModel> Past { get; set; }
        public List<AppointmentViewModel> Cancelled { get; set; }
    }
}