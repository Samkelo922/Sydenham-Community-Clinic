using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Clinic.Models
{
    public class BookAppointmentViewModel
    {
        [Required(ErrorMessage = "Please select a doctor")]
        public int? SelectedDoctorId { get; set; }

        [Required(ErrorMessage = "Please select a date")]
        [DataType(DataType.Date)]
        public DateTime? SelectedDate { get; set; }

        [Required(ErrorMessage = "Please select a time slot")]
        public string SelectedTime { get; set; }

        [Required(ErrorMessage = "Please select a priority")]
        public string Priority { get; set; }

        public List<DoctorViewModel> Doctors { get; set; }
        public List<string> AvailableSlots { get; set; }
        public List<string> BookedSlots { get; set; }
    }
}