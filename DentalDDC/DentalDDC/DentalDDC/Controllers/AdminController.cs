using DentalDDC.Core;
using DentalDDC.Library.Security;
using DentalDDC.Model;
using DentalDDC.Models;
using DentalDDC.Repositories;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;
using static DentalDDC.Controllers.SharedController;
using static DentalDDC.Controllers.HomeController;
using Service = DentalDDC.Model.Service;
using System.Configuration;
using System.Net.Mail;
using System.Net;
using System.Xml.Schema;

namespace DentalDDC.Controllers
{
    public class AdminController : Controller
    {
        private readonly UserRepository userRepository = new UserRepository();
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AdminDashboard()
        {
            int dentistId = AppState.CurrentState.userid; // Ensure you have a way to get the logged-in dentist's ID
            ViewBag.TodayAppointments = userRepository.GetAppointmentsForToday(AppState.CurrentState.userid);

            ViewBag.TotalActiveUsers = userRepository.GetTotalActiveUsers();
            ViewBag.TotalInactiveUsers = userRepository.GetTotalInactiveUsers();
            ViewBag.PendingAppointments = userRepository.GetPendingAppointments();
            ViewBag.ConfirmedAppointments = userRepository.GetConfirmedAppointments();
            ViewBag.CompletedAppointments = userRepository.GetCompletedAppointments();
            var revenue = userRepository.GetTotalRevenue();
            ViewBag.TotalRevenue = userRepository.GetTotalRevenue();
            ViewBag.ServiceCounts = userRepository.GetServiceCounts(AppState.CurrentState.userid); 

            //--> check if may emailnotifs now
            if(userRepository.GetEmailNotifDates()==0)
            {
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                var emails = usersRepo.GetPatientsEmail("Reminder", 0);

                var sendemail = "";
                foreach (var email in emails)
                {
                    sendemail = SendEmail(email.to, email.subject, email.body);

                }
                //--> once done insert
                EmailNotifDate datetoday = new EmailNotifDate();
                datetoday.DateToday = DateTime.Today;
                usersRepo.InsertEmailDates(datetoday);
            }


            return View();
        }

        public string SendEmail(string to, string subject, string body)
        {
            var emailRepo = DentalDDCFactory.EmailFactory.GetEmailRepository();

            string from, pass, messageBody;
            from = ConfigurationManager.AppSettings["EmailFrom"];
            pass = ConfigurationManager.AppSettings["GooglePass"];  //--> get add key from Web.Config
            messageBody = body;

            MailMessage mailMessage = new MailMessage();
            mailMessage.To.Add(to);
            mailMessage.From = new MailAddress(from);
            mailMessage.Subject = subject;
            mailMessage.Body = messageBody;

            SmtpClient smtp = new SmtpClient("smtp.gmail.com");
            smtp.EnableSsl = true;
            smtp.Port = 587;
            smtp.DeliveryMethod = new SmtpDeliveryMethod();
            smtp.Credentials = new NetworkCredential(from, pass);

            try
            {
                smtp.Send(mailMessage);
                return "success";
            }
            catch (Exception e)
            {
                return e.Message;

            }


        }
        public ActionResult Administrators()
        {
            return View();
        }


        public ActionResult Patients()
        {
            return View();
        }

        public ActionResult Payments()
        {
            return View();
        }

        public ActionResult Reports()
        {
            return View();
        }

        public JsonResult GetAppointments()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAppointments(AppState.CurrentState.userid, 0).ToList();


            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetAppointmentsByUserID(int userid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAppointments(userid, 0).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetAppointmentsByPatientID(int userid, int patientid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAppointments(userid, 0).Where(x=>x.UserID==patientid).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetDentalChartByID(int userid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetDentalChartByID(userid).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetDentalChartByEntryID(int userid, int entryid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetDentalChartByID(userid).Where(x=>x.EntryID==entryid).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetAdmins(string filter)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAdmins(filter).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetAdminsByID(int userid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAdminsByID(userid).ToList();
            foreach (var d in data)
            {
                d.ProfilePicture = ImageToBase64(d.ProfilePicture);
            }

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }
        public string ImageToBase64(string directory)
        {
            try
            {
                byte[] imageArray = System.IO.File.ReadAllBytes(directory);
                string mimeType = MimeMappingStealer.GetMimeMapping(directory);

                string base64Img = Convert.ToBase64String(imageArray);
                string PhotoDir = "data:" + mimeType + ";base64," + base64Img;
                return PhotoDir;
            }
            catch
            {
                string PhotoDir = "";
                return PhotoDir;
            }
        }
        public ActionResult Services()
        {
            //var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            var service = userRepository.GetServices().Where(x => x.Duration > 0).ToList();
            foreach(var s in  service)
            {
                s.Image = ImageToBase64(s.Image);
                s.ButtonImage= ImageToBase64(s.ButtonImage);
            }
            

            ViewBag.Services = service;
            return View();
        }


        [HttpPost] // --> insert
        public virtual ActionResult SaveService(string saveType, int serviceid, string title, string description, string price, string duration, string buttonImage, string serviceImage)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var service = new Service(); // var user = new Users();
            service.Title = title;
            service.Description = description;
            service.Price = int.TryParse(price, out var parsedPrice) ? parsedPrice : service.Price;
            service.Duration = int.TryParse(duration, out var parsedDuration) ? parsedDuration : service.Duration;


            //--> check if serviceID or title exists.. if exists, error
            var checkService = userRepository.GetServices().Where(x => x.ServiceID == serviceid || x.Title==title).FirstOrDefault();

            if (checkService == null)
            {
                if (saveType == "submit") //->new
                {
                    service.ButtonImage = buttonImage;
                    service.Image = serviceImage;
                    service.CreatedDate = DateTime.Now;
                    usersRepo.InsertServices(service);
                }
                return Json(new { success = true });
            }
            else
            {
                if (saveType == "submit") //->new
                {
                    return Json(new { success = false, error = "already exists." });
                }
                else
                {
                    service.ButtonImage = (buttonImage != "" && buttonImage != null) ? buttonImage : checkService.ButtonImage;
                    service.Image = (serviceImage != "" && serviceImage != null) ? serviceImage : checkService.Image;

                    service.ModifiedDate = DateTime.Now;
                    service.ServiceID = checkService.ServiceID;
                    usersRepo.UpdateServices(service);
                    return Json(new { success = true });
                }
            }
        }

        [HttpPost] // --> delete
        public virtual ActionResult DeleteService(int serviceId)
        {
            try
            {
                // Get the repository instance
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

                // Check if the service exists
                var service = usersRepo.GetServicesByID(serviceId).FirstOrDefault();

                if (service == null)
                {
                    // Service not found
                    return Json(new { success = false, error = "Service not found." });
                }

                // Delete the service
                usersRepo.DeleteService(serviceId);

                // Return success response
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                // Log.Error("Error deleting service", ex);

                // Return error response
                return Json(new { success = false, error = "An error occurred while deleting the service. Please try again later." });
            }
        }

        [HttpPost] // --> insert
        public virtual ActionResult SaveAdmin(string saveType, int userid, string profilePicture, string firstName, string lastName, 
            int accessID, string phoneNumber, string emailAddress,
            string mondayCheck, string mondayStart, string mondayEnd,
            string tuesdayCheck, string tuesdayStart, string tuesdayEnd,
            string wednesdayCheck, string wednesdayStart, string wednesdayEnd,
            string thursdayCheck, string thursdayStart, string thursdayEnd,
            string fridayCheck, string fridayStart, string fridayEnd,
            string saturdayCheck, string saturdayStart, string saturdayEnd,
            string sundayCheck, string sundayStart, string sundayEnd)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            
            // for accessid, 
            var users = new User();
            users.ProfilePicture = profilePicture;
            users.FirstName = firstName;
            users.LastName = lastName;
            users.AccessID = accessID;
            users.PhoneNumber = phoneNumber;
            users.EmailAddress = emailAddress;

            var checkUser = userRepository.GetUserByEmail(emailAddress).FirstOrDefault();
            if (saveType == "submit" && checkUser != null) //->new
            {
                return Json(new { success = false, error = "Already exists." });
            }
            else if (checkUser == null)
            {
                if (saveType == "submit") //->new
                {
                    users.CreatedDate = DateTime.Now;
                    users.CreatedBy = AppState.CurrentState.userid;
                    usersRepo.Insert(users);
                }

                var checkUser2 = userRepository.GetUserByEmail(emailAddress).FirstOrDefault();
                // For Dentists 
                if (checkUser2.AccessID == 4)
                {
                    var days = new[]
                    {
                new { Day = "Monday", Check = mondayCheck, Start = mondayStart, End = mondayEnd },
                new { Day = "Tuesday", Check = tuesdayCheck, Start = tuesdayStart, End = tuesdayEnd },
                new { Day = "Wednesday", Check = wednesdayCheck, Start = wednesdayStart, End = wednesdayEnd },
                new { Day = "Thursday", Check = thursdayCheck, Start = thursdayStart, End = thursdayEnd },
                new { Day = "Friday", Check = fridayCheck, Start = fridayStart, End = fridayEnd },
                new { Day = "Saturday", Check = saturdayCheck, Start = saturdayStart, End = saturdayEnd },
                new { Day = "Sunday", Check = sundayCheck, Start = sundayStart, End = sundayEnd }
            };

                    foreach (var day in days)
                    {

                        if (day.Check == "on") // Only process if the checkbox is checked
                        {
                            // Prepare the schedule object for this day
                            var sched = new Schedule
                            {
                                UserID = checkUser2.UserID,
                                ScheduleDay = day.Day,
                                ScheduleStart = day.Start,
                                ScheduleEnd = day.End
                            };

                            // Check if a schedule for this day already exists
                            var checkScheduleID = userRepository.GetScheduleByUserIDDay(checkUser2.UserID, day.Day);

                            if (checkScheduleID > 0)
                            {
                                // Update existing schedule
                                sched.ScheduleID = checkScheduleID;
                                userRepository.UpdateSchedule(sched);
                            }
                            else
                            {
                                // Insert new schedule
                                userRepository.InsertSchedule(sched);
                            }
                        }
                        else
                        {
                            // Remove schedule if the day is unchecked
                            var checkScheduleID = userRepository.GetScheduleByUserIDDay(checkUser2.UserID, day.Day);
                            if (checkScheduleID > 0)
                            {
                                userRepository.DeleteSchedule(checkScheduleID);
                            }
                        }
                    }

                }

                return Json(new { success = true });
            }
            else
            {
              
                users.ModifiedBy = AppState.CurrentState.userid;
                 users.ModifiedDate = DateTime.Now;
                 users.UserID = checkUser.UserID;
                userRepository.UpdateAdmin(users);  //--> update user/admin specific columns

                var checkUser2 = userRepository.GetUserByEmail(emailAddress).FirstOrDefault();
                // For Dentists 
                if (checkUser2.AccessID == 4)
                {
                    var days = new[]
                    {
                new { Day = "Monday", Check = mondayCheck, Start = mondayStart, End = mondayEnd },
                new { Day = "Tuesday", Check = tuesdayCheck, Start = tuesdayStart, End = tuesdayEnd },
                new { Day = "Wednesday", Check = wednesdayCheck, Start = wednesdayStart, End = wednesdayEnd },
                new { Day = "Thursday", Check = thursdayCheck, Start = thursdayStart, End = thursdayEnd },
                new { Day = "Friday", Check = fridayCheck, Start = fridayStart, End = fridayEnd },
                new { Day = "Saturday", Check = saturdayCheck, Start = saturdayStart, End = saturdayEnd },
                new { Day = "Sunday", Check = sundayCheck, Start = sundayStart, End = sundayEnd }
            };

                    foreach (var day in days)
                    {

                        if (day.Check == "on") // Only process if the checkbox is checked
                        {
                            // Prepare the schedule object for this day
                            var sched = new Schedule
                            {
                                UserID = checkUser2.UserID,
                                ScheduleDay = day.Day,
                                ScheduleStart = day.Start,
                                ScheduleEnd = day.End
                            };

                            // Check if a schedule for this day already exists
                            var checkScheduleID = userRepository.GetScheduleByUserIDDay(checkUser2.UserID, day.Day);

                            if (checkScheduleID > 0)
                            {
                                // Update existing schedule
                                sched.ScheduleID = checkScheduleID;
                                userRepository.UpdateSchedule(sched);
                            }
                            else
                            {
                                // Insert new schedule
                                userRepository.InsertSchedule(sched);
                            }
                        }
                        else
                        {
                            // Remove schedule if the day is unchecked
                            var checkScheduleID = userRepository.GetScheduleByUserIDDay(checkUser2.UserID, day.Day);
                            if (checkScheduleID > 0)
                            {
                                userRepository.DeleteSchedule(checkScheduleID);
                            }
                        }
                    }

                }

                return Json(new { success = true });   
            }
        }

        [HttpPost] // --> delete
        public virtual ActionResult DeleteAdmin(int userid)
        {
            try
            {
                // Get the repository instance
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

                // Check if the service exists
                var admin = usersRepo.GetAdminsByID(userid).FirstOrDefault();

                if (admin == null)
                {
                    // Service not found
                    return Json(new { success = false, error = "Admin not found." });
                }

                // Delete the service
                usersRepo.DeleteAdmin(userid);

                // Return success response
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                // Log.Error("Error deleting service", ex);

                // Return error response
                return Json(new { success = false, error = "An error occurred while deleting the service. Please try again later." });
            }
        }

        public JsonResult GetPatients()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetPatients().ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };

        }

        //public JsonResult GetPatients()
        //{
        //    var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

        //    var data = usersRepo.GetPatients().ToList();

        //    return new JsonResult
        //    {
        //        Data = data,
        //        JsonRequestBehavior = JsonRequestBehavior.AllowGet
        //    };

        //}

        [HttpPost] // --> delete patient
        public virtual ActionResult DeletePatient(int userid)
        {
            try
            {
                // Get the repository instance
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

                // Check if the service exists
                var patient = usersRepo.GetPatientsByID(userid).FirstOrDefault();

                if (patient == null)
                {
                    // Service not found
                    return Json(new { success = false, error = "Patient not found." });
                }

                // Delete the service
                usersRepo.DeletePatient(userid);

                // Return success response
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "An error occurred while deleting the service. Please try again later." });
            }
        }

        public ActionResult PatientProfile(int userid)
        {
            var user = userRepository.GetUserByUserID(userid).FirstOrDefault();

            //if (user == null || user.AccessID != 2)
            //{
            //    return RedirectToAction("ErrorPage"); // Handle invalid patients
            //}

            var patientProfile = new UserProfileViewModel
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailAddress = user.EmailAddress,
                ProfilePicture = (user.ProfilePicture != null || user.ProfilePicture != "") ? ImageToBase64(user.ProfilePicture) : "",
                PhoneNumber = user.PhoneNumber,
                Birthday = Convert.ToDateTime(user.Birthday),
                AccessID = Convert.ToInt32(user.AccessID),
                AccessType = userRepository.GetAccessType(Convert.ToInt32(user.AccessID)),
                GuardianName = user.GuardianName,
                GuardianPhoneNumber = user.GuardianPhoneNumber,
                Sex = user.Sex.HasValue ? user.Sex.Value.ToString() : string.Empty,
                Address = user.Address,
                Occupation = user.Occupation,
                CivilStatus = user.CivilStatus,
                Anemia = user.Anemia.GetValueOrDefault(false),
                Diabetes = user.Diabetes.GetValueOrDefault(false),
                Hepatitis = user.Hepatitis.GetValueOrDefault(false),
                Asthma = user.Asthma.GetValueOrDefault(false),
                AbnormalHeartCondition = user.AbnormalHeartCondition.GetValueOrDefault(false),
                AbnormalBleeding = user.AbnormalBleeding.GetValueOrDefault(false),
                RheumaticHeartDisease = user.RheumaticHeartDisease.GetValueOrDefault(false),
                HeartMurmur = user.HeartMurmur.GetValueOrDefault(false),
                HighBloodPressure = user.HighBloodPressure.GetValueOrDefault(false),
                BloodPressure = user.BloodPressure,
                Allergies = user.Allergies.GetValueOrDefault(false),
                Penicillin = user.Penicillin.GetValueOrDefault(false),
                LocalAnesthetic = user.LocalAnesthetic.GetValueOrDefault(false),
                TakingMedicine = user.TakingMedicine.GetValueOrDefault(false),
                MedicineDetails = user.MedicineDetails,
                UnderPhysicianCare = user.UnderPhysicianCare.GetValueOrDefault(false),
                PhysicianName = user.PhysicianName,
                PhysicianPhoneNumber = user.PhysicianPhoneNumber,
                EmergencyContactPerson = user.EmergencyContactPerson,
                EmergencyContactAddress = user.EmergencyContactAddress,
                EmergencyContactPhoneNumber = user.EmergencyContactPhoneNumber,
            };

            var ScheduleEntries = userRepository.GetScheduleByUserID(user.UserID).ToList();
            var DentalChartEntries = userRepository.GetDentalChartByID(user.UserID).ToList();

            //ViewBag.UserID = user.UserID;
            ViewBag.User = user;
            ViewBag.ScheduleEntries = ScheduleEntries;
            ViewBag.DentalChartEntries = DentalChartEntries;

            return View(patientProfile);
        }

        [HttpPost] // --> view patient profile
        public virtual ActionResult ViewPatient(int userid)
        {
            try
            {
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                var patient = usersRepo.GetPatientsByID(userid).FirstOrDefault();

                if (patient == null)
                {
                    return Json(new { success = false, error = "Patient not found." });
                }

                //return RedirectToAction("PatientProfile", "Admin", new { patient = userid });
                return Json(new { success = true, redirectUrl = Url.Action("PatientProfile", "Admin", new { patient = userid }) });

            }
            catch (Exception ex)
            {
                // Log the error if necessary
                return Json(new { success = false, error = "An error occurred while viewing the patient. Please try again later." });
            }
        }


        [HttpPost] // --> delete
        public virtual ActionResult DeleteDentalChart(int entryid)
        {
            try
            {
                // Get the repository instance
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

                // Check if the service exists
                var dentalchart = usersRepo.GetDentalChartByID(entryid).FirstOrDefault();

                if (dentalchart == null)
                {
                    // Service not found
                    return Json(new { success = false, error = "Admin not found." });
                }

                // Delete the service
                usersRepo.DeleteDentalChart(entryid);

                // Return success response
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                // Log.Error("Error deleting service", ex);

                // Return error response
                return Json(new { success = false, error = "An error occurred while deleting the dental chart. Please try again later." });
            }
        }

        //[HttpPost] // --> insert
        //public virtual ActionResult SaveDentalChart(string saveType, int userid, int entryid, string toothNumber, string toothStatus)
        //{
        //    var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

        //    var dc = new DentalChart(); // var user = new Users();
        //    dc.ToothNumber = toothNumber;
        //    dc.ToothStatus = toothStatus;

        //    var checkDentalChart = userRepository.GetDentalChartByID(entryid).FirstOrDefault();
        //    var checkTooth = userRepository.GetToothByToothNumber(toothNumber).FirstOrDefault();
        //    if (toothNumber == null)
        //    {
        //        if (saveType == "submit") //->new
        //        {
        //            dc.LastUpdated = DateTime.Now;
        //            usersRepo.InsertDentalChart(dc);
        //        }
        //        return Json(new { success = true });
        //    }
        //    else
        //    {
        //        if (saveType == "submit" && checkTooth != null) //->new
        //        {
        //            return Json(new { success = false, error = "Already exists." });
        //        }
        //        else
        //        {

        //            dc.LastUpdated = DateTime.Now;
        //            dc.EntryID = checkDentalChart.EntryID;
        //            usersRepo.UpdateDentalChart(dc);

        //            return Json(new { success = true });
        //        }
        //    }
        //}

        [HttpPost] 
        public virtual ActionResult SaveDentalChart(string saveType, int userid, int entryid, string toothNumber, string toothStatus)
        {
            try
            {
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

                // Get the currently logged-in user (assumed to be a dentist)
                var currentUser = AppState.CurrentState.accessID;
                if (currentUser != 4)
                {
                    return Json(new { success = false, error = "Unauthorized access." });
                }

                // Check if the patient exists
                var patient = usersRepo.GetUserByUserID(userid);

                //if (patient == null || patient.accessID != 2)
                //{
                //    return Json(new { success = false, error = "Invalid patient." });F
                //}

                var dc = new DentalChart(); // var user = new Users();
                dc.UserID = userid;
                dc.ToothNumber = toothNumber;
                dc.ToothStatus = toothStatus;
                dc.LastUpdated = DateTime.Now;

                var checkDentalChart = usersRepo.GetDentalChartByID(entryid).FirstOrDefault();
                var checkTooth = usersRepo.GetToothByToothNumber(toothNumber, userid)?.FirstOrDefault(); // Check per patient

                if (string.IsNullOrEmpty(toothNumber))
                {
                    return Json(new { success = false, error = "Tooth number is required." });
                }

                if (saveType == "submit")
                {
                    if (checkTooth != null)
                    {
                        return Json(new { success = false, error = "Tooth entry already exists for this patient." });
                    }

                    if (checkDentalChart == null) // Insert new entry
                    {
                        usersRepo.InsertDentalChart(dc);
                    }


                    return Json(new { success = true });
                }
                else
                {
                    dc.EntryID = checkDentalChart.EntryID;
                    usersRepo.UpdateDentalChart(dc);

                    return Json(new { success = true });
                }
            }
            catch
            {
                return Json(new { success = false, error = "Invalid data." });
            }
        }

        public JsonResult GetSalesReport(string startdate, string enddate)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetSalesReport(startdate, enddate).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetSalesReportByID(int paymentid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetSalesReportByID(paymentid).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }
    }
}