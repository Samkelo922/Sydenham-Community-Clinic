using Clinic.Models;
using System;
using System.Web.Mvc;

namespace Clinic.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string connectionString =
                System.Configuration.ConfigurationManager
                .ConnectionStrings["ClinicConnection"]
                .ConnectionString;

            using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
            SELECT
                UserID,
                FirstName,
                Email,
                PasswordHash,
                Role,
                IsActive
            FROM Users
            WHERE Email = @Email";

                using (var command = new System.Data.SqlClient.SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Email", model.Email);

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            ModelState.AddModelError(
                                "",
                                "Invalid email or password."
                            );

                            return View(model);
                        }

                        int userID = Convert.ToInt32(reader["UserID"]);
                        string firstName = reader["FirstName"].ToString();
                        string email = reader["Email"].ToString();
                        string passwordHash = reader["PasswordHash"].ToString();
                        string databaseRole = reader["Role"].ToString();
                        bool isActive = Convert.ToBoolean(reader["IsActive"]);

                        // Check whether the account is active
                        if (!isActive)
                        {
                            ModelState.AddModelError(
                                "",
                                "Your account is currently inactive. Please contact the clinic."
                            );

                            return View(model);
                        }

                        // Check password
                        bool passwordCorrect;

                        try
                        {
                            passwordCorrect =
                                BCrypt.Net.BCrypt.Verify(
                                    model.Password,
                                    passwordHash
                                );
                        }
                        catch
                        {
                            passwordCorrect = false;
                        }

                        if (!passwordCorrect)
                        {
                            ModelState.AddModelError(
                                "",
                                "Invalid email or password."
                            );

                            return View(model);
                        }

                        // Check selected role against database role
                        if (!string.Equals(
                            databaseRole,
                            model.Role,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            ModelState.AddModelError(
                                "",
                                "The selected account type does not match this account."
                            );

                            return View(model);
                        }

                        // Store authenticated user information
                        Session["UserID"] = userID;
                        Session["FirstName"] = firstName;
                        Session["Email"] = email;
                        Session["Role"] = databaseRole;

                        // Create Forms Authentication session
                        System.Web.Security.FormsAuthentication.SetAuthCookie(
                            email,
                            model.RememberMe
                        );

                        // Update LastLoginAt
                        reader.Close();

                        string updateLogin = @"
                    UPDATE Users
                    SET LastLoginAt = GETDATE()
                    WHERE UserID = @UserID";

                        using (var updateCommand =
                            new System.Data.SqlClient.SqlCommand(
                                updateLogin,
                                connection))
                        {
                            updateCommand.Parameters.AddWithValue(
                                "@UserID",
                                userID
                            );

                            updateCommand.ExecuteNonQuery();
                        }

                        // Redirect according to database role
                        if (databaseRole.Equals(
                            "Patient",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction(
                                "Index",
                                "PatientDashboard"
                            );
                        }

                        if (databaseRole.Equals(
                            "Doctor",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction(
                                "Index",
                                "DoctorDashboard"
                            );
                        }

                        if (databaseRole.Equals(
                            "Admin",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            return RedirectToAction(
                                "Index",
                                "AdminDashboard"
                            );
                        }

                        ModelState.AddModelError(
                            "",
                            "Your account has an invalid role."
                        );

                        return View(model);
                    }
                }
            }
        }

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            using (var connection = new System.Data.SqlClient.SqlConnection(
                System.Configuration.ConfigurationManager
                    .ConnectionStrings["ClinicConnection"]
                    .ConnectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Check whether email already exists
                        string checkEmailQuery = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE Email = @Email";

                        using (var checkCommand = new System.Data.SqlClient.SqlCommand(
                            checkEmailQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@Email", model.Email);

                            int existingUser = (int)checkCommand.ExecuteScalar();

                            if (existingUser > 0)
                            {
                                transaction.Rollback();

                                ModelState.AddModelError(
                                    "Email",
                                    "An account with this email address already exists.");

                                return View(model);
                            }
                        }

                        // Create the user account
                        string userQuery = @"
                    INSERT INTO Users
                    (
                        FirstName, LastName, Email, PasswordHash, Role, IsActive
                    )
                    OUTPUT INSERTED.UserID
                    VALUES
                    (
                        @FirstName, @LastName, @Email, @PasswordHash, 'Patient', 1
                    )";

                        int userID;

                        using (var userCommand = new System.Data.SqlClient.SqlCommand(
                            userQuery, connection, transaction))
                        {
                            userCommand.Parameters.AddWithValue("@FirstName", model.FirstName);
                            userCommand.Parameters.AddWithValue("@LastName", model.LastName);
                            userCommand.Parameters.AddWithValue("@Email", model.Email);
                            string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

                            userCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);

                            userID = (int)userCommand.ExecuteScalar();
                        }

                        // Create patient record
                        string patientQuery = @"
                    INSERT INTO Patients
                    (
                        UserID, DateOfBirth, Gender, IDNumber,
                        PhoneNumber, Address, City, Province, PostalCode,
                        EmergencyContactName, EmergencyContactPhone, EmergencyContactRelationship
                    )
                    VALUES
                    (
                        @UserID, @DateOfBirth, @Gender, @IDNumber,
                        @PhoneNumber, @Address, @City, @Province, @PostalCode,
                        @EmergencyContactName, @EmergencyContactPhone, @EmergencyContactRelationship
                    )";

                        using (var patientCommand = new System.Data.SqlClient.SqlCommand(
                            patientQuery, connection, transaction))
                        {
                            patientCommand.Parameters.AddWithValue("@UserID", userID);
                            patientCommand.Parameters.AddWithValue("@DateOfBirth", model.DateOfBirth);
                            patientCommand.Parameters.AddWithValue("@Gender", model.Gender);
                            patientCommand.Parameters.AddWithValue("@IDNumber", model.IDNumber);
                            patientCommand.Parameters.AddWithValue("@PhoneNumber", model.PhoneNumber);
                            patientCommand.Parameters.AddWithValue("@Address", model.Address);
                            patientCommand.Parameters.AddWithValue("@City", model.City);
                            patientCommand.Parameters.AddWithValue("@Province", model.Province);
                            patientCommand.Parameters.AddWithValue("@PostalCode", model.PostalCode);
                            patientCommand.Parameters.AddWithValue("@EmergencyContactName", model.EmergencyContactName);
                            patientCommand.Parameters.AddWithValue("@EmergencyContactPhone", model.EmergencyContactPhone);
                            patientCommand.Parameters.AddWithValue("@EmergencyContactRelationship", model.EmergencyContactRelationship);

                            patientCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        TempData["RegistrationSuccess"] =
                            "Your patient account has been created successfully. Please log in to continue.";

                        return RedirectToAction("Login", "Account");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        // Log the real exception server-side only (Output window / Trace log).
                        // NEVER show ex.Message directly to the user — it can leak table names,
                        // column names, and other schema/database details to anyone testing
                        // the form, which is a security risk once this is public.
                        System.Diagnostics.Trace.TraceError(
                            "Registration failed: " + ex.ToString());

                        ModelState.AddModelError(
                            "",
                            "We couldn't complete your registration due to a system error. " +
                            "Please try again, and if the problem continues, contact the clinic for assistance.");

                        return View(model);
                    }
                }
            }
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            System.Web.Security.FormsAuthentication.SignOut();

            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login", "Account");
        }
    }
}