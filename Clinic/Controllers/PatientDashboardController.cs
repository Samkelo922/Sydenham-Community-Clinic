using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Clinic.Models;

namespace Clinic.Controllers
{
    [Authorize]
    public class PatientDashboardController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.ActivePage = "Dashboard";

            var model = new PatientDashboardViewModel
            {
                PatientFirstName = Session["FirstName"]?.ToString(),

                NextAppointment = new AppointmentViewModel
                {
                    AppointmentId = 101,
                    DoctorName = "Dr. Sarah Ndlovu",
                    Specialty = "General Practitioner",
                    AppointmentDate = DateTime.Today.AddDays(3),
                    AppointmentTime = "09:30",
                    Priority = "Normal",
                    Status = "Confirmed"
                },

                UpcomingCount = 2,
                PastCount = 4,

                RecentAppointments = new List<AppointmentViewModel>
                {
                    new AppointmentViewModel
                    {
                        AppointmentId = 101,
                        DoctorName = "Dr. Sarah Ndlovu",
                        Specialty = "General Practitioner",
                        AppointmentDate = DateTime.Today.AddDays(3),
                        AppointmentTime = "09:30",
                        Priority = "Normal",
                        Status = "Confirmed"
                    },

                    new AppointmentViewModel
                    {
                        AppointmentId = 98,
                        DoctorName = "Sister Zanele Khumalo",
                        Specialty = "Clinical Nurse Practitioner",
                        AppointmentDate = DateTime.Today.AddDays(-10),
                        AppointmentTime = "11:00",
                        Priority = "Normal",
                        Status = "Completed"
                    },

                    new AppointmentViewModel
                    {
                        AppointmentId = 95,
                        DoctorName = "Dr. Thabo Mokoena",
                        Specialty = "Family Medicine",
                        AppointmentDate = DateTime.Today.AddDays(-20),
                        AppointmentTime = "14:30",
                        Priority = "Emergency",
                        Status = "Completed"
                    }
                }
            };

            return View(model);
        }
    }
}