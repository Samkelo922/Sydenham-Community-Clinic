using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace Clinic.Models
{
    public class RegisterViewModel
    {
        // ============================
        // PERSONAL DETAILS
        // ============================

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; }


        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; }


        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }


        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender")]
        public string Gender { get; set; }


        // ============================
        // SOUTH AFRICAN IDENTIFICATION
        // ============================

        [Required(ErrorMessage = "ID or passport number is required")]
        [Display(Name = "South African ID / Passport Number")]
        [StringLength(20)]
        public string IDNumber { get; set; }


        // ============================
        // CONTACT DETAILS
        // ============================

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        [StringLength(255)]
        public string Email { get; set; }


        [Required(ErrorMessage = "Mobile number is required")]
        [Display(Name = "Mobile Number")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }


        // ============================
        // ADDRESS
        // ============================

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Residential Address")]
        [StringLength(200)]
        public string Address { get; set; }


        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City / Town")]
        [StringLength(100)]
        public string City { get; set; }


        [Required(ErrorMessage = "Province is required")]
        [Display(Name = "Province")]
        public string Province { get; set; }


        [Required(ErrorMessage = "Postal code is required")]
        [Display(Name = "Postal Code")]
        [StringLength(10)]
        public string PostalCode { get; set; }


        // ============================
        // EMERGENCY CONTACT
        // ============================

        [Required(ErrorMessage = "Emergency contact name is required")]
        [Display(Name = "Emergency Contact Name")]
        [StringLength(100)]
        public string EmergencyContactName { get; set; }


        [Required(ErrorMessage = "Emergency contact number is required")]
        [Display(Name = "Emergency Contact Number")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [StringLength(20)]
        public string EmergencyContactPhone { get; set; }


        [Required(ErrorMessage = "Relationship is required")]
        [Display(Name = "Relationship")]
        public string EmergencyContactRelationship { get; set; }


        // ============================
        // ACCOUNT SECURITY
        // ============================

        [Required(ErrorMessage = "Password is required")]
        [StringLength(
            100,
            MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters"
        )]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }


        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare(
            "Password",
            ErrorMessage = "Passwords do not match"
        )]
        public string ConfirmPassword { get; set; }


        // ============================
        // CONSENT
        // ============================

        [Required(
            ErrorMessage =
            "You must agree to the clinic's terms and privacy policy"
        )]
        [Display(Name = "I agree to the Terms and Privacy Policy")]
        public bool AcceptTerms { get; set; }
    }
}