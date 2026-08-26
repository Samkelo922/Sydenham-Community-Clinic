using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace Clinic.Models
{
    public class DoctorViewModel
    {
        public int DoctorId { get; set; }
        public string Title { get; set; } // "Dr." or "Sister"
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Specialty { get; set; }
        public string Bio { get; set; }

        public string FullName
        {
            get { return Title + " " + FirstName + " " + LastName; }
        }

        public string Initials
        {
            get { return (FirstName.Substring(0, 1) + LastName.Substring(0, 1)).ToUpper(); }
        }
    }
}