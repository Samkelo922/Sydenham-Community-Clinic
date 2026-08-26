using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Clinic.Models
{
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string DoctorName { get; set; }
        public string Specialty { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string Priority { get; set; } // Normal / Emergency
        public string Status { get; set; }   // Confirmed / Pending / Completed / Cancelled
    }
}