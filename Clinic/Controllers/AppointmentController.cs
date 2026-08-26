using Clinic.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace Clinic.Controllers
{
    public class AppointmentController : Controller
    {
        // Mock doctor list — replace with a real database query once Doctors table exists
        private List<DoctorViewModel> GetDoctors()
        {
            return new List<DoctorViewModel>
            {
                new DoctorViewModel { DoctorId = 1, Title = "Dr.", FirstName = "Sarah", LastName = "Ndlovu", Specialty = "General Practitioner", Bio = "Focuses on everyday health concerns and preventative care." },
                new DoctorViewModel { DoctorId = 2, Title = "Dr.", FirstName = "Thabo", LastName = "Mokoena", Specialty = "Family Medicine", Bio = "Cares for patients of all ages, from children to seniors." },
                new DoctorViewModel { DoctorId = 3, Title = "Dr.", FirstName = "Aisha", LastName = "Patel", Specialty = "Pediatrics", Bio = "Specialist care for infants, children and teenagers." },
                new DoctorViewModel { DoctorId = 4, Title = "Sister", FirstName = "Zanele", LastName = "Khumalo", Specialty = "Clinical Nurse Practitioner", Bio = "Handles check-ups, chronic care and minor treatments." },
                new DoctorViewModel { DoctorId = 5, Title = "Dr.", FirstName = "Michael", LastName = "Botha", Specialty = "General Practitioner", Bio = "General health consultations and referrals." },
                new DoctorViewModel { DoctorId = 6, Title = "Dr.", FirstName = "Lindiwe", LastName = "Zulu", Specialty = "Family Medicine", Bio = "Long-term patient care and family health planning." }
            };
        }

        [HttpGet]
        public ActionResult Book()
        {
            ViewBag.ActivePage = "Book";

            var model = new BookAppointmentViewModel
            {
                Doctors = GetDoctors(),
                AvailableSlots = GenerateSlots(),
                BookedSlots = new List<string> { "09:00", "09:30", "13:00" } // mock taken slots
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Book(BookAppointmentViewModel model)
        {
            // TODO: once the Appointments table exists, insert the booking here.

            ViewBag.ActivePage = "Book";
            model.Doctors = GetDoctors();
            model.AvailableSlots = GenerateSlots();
            model.BookedSlots = new List<string> { "09:00", "09:30", "13:00" };

            TempData["BookingSuccess"] = "Your appointment request has been submitted.";

            return RedirectToAction("MyAppointments");
        }

        [HttpGet]
        public ActionResult MyAppointments()
        {
            ViewBag.ActivePage = "MyAppointments";

            var model = new MyAppointmentsViewModel
            {
                Upcoming = new List<AppointmentViewModel>
                {
                    new AppointmentViewModel { AppointmentId = 101, DoctorName = "Dr. Sarah Ndlovu", Specialty = "General Practitioner", AppointmentDate = DateTime.Today.AddDays(3), AppointmentTime = "09:30", Priority = "Normal", Status = "Confirmed" },
                    new AppointmentViewModel { AppointmentId = 104, DoctorName = "Dr. Aisha Patel", Specialty = "Pediatrics", AppointmentDate = DateTime.Today.AddDays(9), AppointmentTime = "11:30", Priority = "Emergency", Status = "Pending" }
                },
                Past = new List<AppointmentViewModel>
                {
                    new AppointmentViewModel { AppointmentId = 98, DoctorName = "Sister Zanele Khumalo", Specialty = "Clinical Nurse Practitioner", AppointmentDate = DateTime.Today.AddDays(-10), AppointmentTime = "11:00", Priority = "Normal", Status = "Completed" },
                    new AppointmentViewModel { AppointmentId = 95, DoctorName = "Dr. Thabo Mokoena", Specialty = "Family Medicine", AppointmentDate = DateTime.Today.AddDays(-20), AppointmentTime = "14:30", Priority = "Emergency", Status = "Completed" }
                },
                Cancelled = new List<AppointmentViewModel>
                {
                    new AppointmentViewModel { AppointmentId = 90, DoctorName = "Dr. Michael Botha", Specialty = "General Practitioner", AppointmentDate = DateTime.Today.AddDays(-30), AppointmentTime = "10:00", Priority = "Normal", Status = "Cancelled" }
                }
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult Cancel(int id)
        {
            // TODO: update Appointments.Status = 'Cancelled' once the database is wired up
            TempData["CancelSuccess"] = "Appointment cancelled successfully.";
            return RedirectToAction("MyAppointments");
        }

        [HttpGet]
        public ActionResult Reschedule(int id)
        {
            ViewBag.ActivePage = "MyAppointments";
            ViewBag.AppointmentId = id;

            var model = new BookAppointmentViewModel
            {
                Doctors = GetDoctors(),
                AvailableSlots = GenerateSlots(),
                BookedSlots = new List<string> { "10:00", "10:30" }
            };

            return View("Book", model); // reuse the Book view for rescheduling
        }

        private List<string> GenerateSlots()
        {
            var slots = new List<string>();
            var time = new DateTime(2000, 1, 1, 8, 0, 0);
            var end = new DateTime(2000, 1, 1, 17, 0, 0);

            while (time < end)
            {
                slots.Add(time.ToString("HH:mm"));
                time = time.AddMinutes(30);
            }

            return slots;
        }
    }
}