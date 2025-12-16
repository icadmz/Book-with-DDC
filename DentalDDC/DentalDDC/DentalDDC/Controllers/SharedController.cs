using DentalDDC.Core;
using DentalDDC.Library.Security;
using DentalDDC.Model;
using DentalDDC.Models;
using DentalDDC.Repositories;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace DentalDDC.Controllers
{
    public class SharedController : Controller
    {
        private readonly UserRepository userRepository = new UserRepository();
        // GET: Shared
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Appointments()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            ViewBag.Dentists = usersRepo.GetDentists();
            ViewBag.Services = usersRepo.GetServices();
            // ViewBag.Status = usersRepo.GetStatus();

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

        public JsonResult GetAppointmentsByID(int appointmentid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAppointments(AppState.CurrentState.userid, appointmentid).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        //public virtual ActionResult SubmitAppointment(string appointmentid, string dentistid, string serviceid, string appointmentstart, string status, string paymentmethod)
        //{
        //    var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
        //    var services = usersRepo.GetServicesByID(Convert.ToInt32(serviceid)).ToList();

        //    var appoint = new Appointment(); //--> calling of table, will also call columns
        //    appoint.AppointmentID = Convert.ToInt32(appointmentid);
        //    appoint.DoctorID = Convert.ToInt32(dentistid);
        //    appoint.ServiceID = Convert.ToInt32(serviceid);
        //    appoint.AppointmentStart = Convert.ToDateTime(appointmentstart);
        //    appoint.Duration = Convert.ToInt32(services[0].Duration);
        //    appoint.AppointmentEnd = Convert.ToDateTime(appointmentstart).AddMinutes(Convert.ToDouble(appoint.Duration));
        //    appoint.Status = status;
        //    appoint.PaymentMethod = paymentmethod;


        //    //--> for update
        //    //appoint.ModifiedDate = DateTime.Now;
        //    usersRepo.UpdateAppoint(appoint);
        //    return Json(new { success = true });

        //}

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

        public static class MimeMappingStealer
        {
            // The get mime mapping method info
            private static readonly MethodInfo _getMimeMappingMethod = null;

            /// <summary>
            /// Static constructor sets up reflection.
            /// </summary>
            static MimeMappingStealer()
            {
                // Load hidden mime mapping class and method from System.Web
                var assembly = Assembly.GetAssembly(typeof(HttpApplication));
                Type mimeMappingType = assembly.GetType("System.Web.MimeMapping");
                _getMimeMappingMethod = mimeMappingType.GetMethod("GetMimeMapping",
                    BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                    BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
            }

            /// <summary>
            /// Exposes the hidden Mime mapping method.
            /// </summary>
            /// <param name="fileName">The file name.</param>
            /// <returns>The mime mapping.</returns>
            public static string GetMimeMapping(string fileName)
            {
                return (string)_getMimeMappingMethod.Invoke(null /*static method*/, new[] { fileName });
            }
        }

        public ActionResult UserProfile()
        {
            var currentUser = AppState.CurrentState;
            var user = userRepository.GetUserByUserID(currentUser.userid).FirstOrDefault();


            //if (user != null)
            //{
            var userProfile = new UserProfileViewModel
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailAddress = user.EmailAddress,
                ProfilePicture = (user.ProfilePicture != null && user.ProfilePicture != "") ? ImageToBase64(user.ProfilePicture) : "",
                PhoneNumber = user.PhoneNumber,
                Birthday = user.Birthday.GetValueOrDefault(),
                AccessID = user.AccessID.GetValueOrDefault(2),
                AccessType = userRepository.GetAccessType(user.AccessID.GetValueOrDefault(2)),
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
            var DentalChartEntries = userRepository.GetDentalChartByUserID(user.UserID).ToList();



            ViewBag.User = user;
            ViewBag.ScheduleEntries = ScheduleEntries;
            ViewBag.DentalChartEntries = DentalChartEntries;

            return View(userProfile);
            //}

            //return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ImageUpload()
        {

            //var file = Request.Files[0];
            //string fileLocation = ConfigurationManager.AppSettings["ImageLocation"];
            //var physicalPath = @fileLocation;


            //string saveLocation = physicalPath + "\\" + Path.GetFileName(file.FileName);
            //file.SaveAs(saveLocation);

            var file = Request.Files[0];
            string folderPath = Server.MapPath(ConfigurationManager.AppSettings["ImageLocation"]);

            string saveLocation = folderPath + Path.GetFileName(file.FileName);
            file.SaveAs(saveLocation);

            return Json(new { success = true, error = saveLocation });
        }

        [HttpPost]
        public ActionResult SaveUserProfile(
        int userid, string profilepic, string phonenumber,
        string address, string sex, string birthday, string civilStatus, string occupation,
        string guardianName, string guardianPhoneNumber,
        string anemia, string diabetes, string hepatitis, string asthma, string abnormalHeartCondition,
        string abnormalBleeding, string rheumaticHeartDisease, string heartMurmur, string highBloodPressure,
        string bloodPressure, string allergies, string penicillin, string localAnesthetic,
        string takingMedicine, string medicineDetails, string underPhysicianCare,
        string physicianName, string physicianPhoneNumber, string emergencyContactPerson,
        string emergencyContactAddress, string emergencyContactPhoneNumber,
        string mondayCheck, string mondayStart, string mondayEnd,
        string tuesdayCheck, string tuesdayStart, string tuesdayEnd,
        string wednesdayCheck, string wednesdayStart, string wednesdayEnd,
        string thursdayCheck, string thursdayStart, string thursdayEnd,
        string fridayCheck, string fridayStart, string fridayEnd,
        string saturdayCheck, string saturdayStart, string saturdayEnd,
        string sundayCheck, string sundayStart, string sundayEnd)
        {
            // Fetch user from database
            var user = userRepository.GetUserByUserID(userid).FirstOrDefault();

            if (user != null)
            {
                // Update user's basic information
                user.ProfilePicture = profilepic;
                user.FirstName = AppState.CurrentState.firstname;
                user.LastName = AppState.CurrentState.lastname;
                user.EmailAddress = AppState.CurrentState.email;
                user.PhoneNumber = phonenumber;
                user.Address = address;
                user.Sex = Convert.ToChar(sex);
                user.Birthday = Convert.ToDateTime(birthday);

                if (user.AccessID == 2)
                {
                    user.CivilStatus = civilStatus;
                    user.Occupation = occupation;
                    user.GuardianName = guardianName;
                    user.GuardianPhoneNumber = guardianPhoneNumber;

                    user.Anemia = Convert.ToBoolean(anemia);
                    user.Diabetes = Convert.ToBoolean(diabetes);
                    user.Hepatitis = Convert.ToBoolean(hepatitis);
                    user.Asthma = Convert.ToBoolean(asthma);
                    user.AbnormalHeartCondition = Convert.ToBoolean(abnormalHeartCondition);
                    user.AbnormalBleeding = Convert.ToBoolean(abnormalBleeding);
                    user.RheumaticHeartDisease = Convert.ToBoolean(rheumaticHeartDisease);
                    user.HeartMurmur = Convert.ToBoolean(heartMurmur);
                    user.HighBloodPressure = Convert.ToBoolean(highBloodPressure);
                    user.BloodPressure = bloodPressure;
                    user.Allergies = Convert.ToBoolean(allergies);
                    user.Penicillin = Convert.ToBoolean(penicillin);
                    user.LocalAnesthetic = Convert.ToBoolean(localAnesthetic);
                    user.TakingMedicine = Convert.ToBoolean(takingMedicine);
                    user.MedicineDetails = medicineDetails;
                    user.UnderPhysicianCare = Convert.ToBoolean(underPhysicianCare);
                    user.PhysicianName = physicianName;
                    user.PhysicianPhoneNumber = physicianPhoneNumber;
                    user.EmergencyContactPerson = emergencyContactPerson;
                    user.EmergencyContactAddress = emergencyContactAddress;
                    user.EmergencyContactPhoneNumber = emergencyContactPhoneNumber;
                }

                // Save updated user information
                userRepository.Update(user);

                // For Dentists 
                if (user.AccessID == 4)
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
                                UserID = user.UserID,
                                ScheduleDay = day.Day,
                                ScheduleStart = day.Start,
                                ScheduleEnd = day.End
                            };

                            // Check if a schedule for this day already exists
                            var checkScheduleID = userRepository.GetScheduleByUserIDDay(userid, day.Day);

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
                            var checkScheduleID = userRepository.GetScheduleByUserIDDay(userid, day.Day);
                            if (checkScheduleID > 0)
                            {
                                userRepository.DeleteSchedule(checkScheduleID);
                            }
                        }
                    }

                }

                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        [HttpPost]
        public JsonResult UploadProfilePicture(HttpPostedFileBase ProfilePictureUpload)
        {
            if (ProfilePictureUpload != null && ProfilePictureUpload.ContentLength > 0)
            {
                try
                {

                    // Generate a unique file name to avoid conflicts
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ProfilePictureUpload.FileName);
                    string path = Path.Combine(Server.MapPath(ConfigurationManager.AppSettings["ImageLocation"]), fileName);
                    ProfilePictureUpload.SaveAs(path);

                    // Return the file path for the frontend to use
                    return Json(new { success = true, filePath = Url.Content(path) });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Error uploading file: " + ex.Message });
                }
            }
            return Json(new { success = false, message = "No file uploaded" });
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

        // LANCE NOTIFS & MESSAGES

        //public JsonResult GetNotifications(int userID, int id, string message, string timestamp)
        //{
        //    var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository(); // Get the repository instance

        //    var notifications = usersRepo.GetNotifications(userID)  // Fetch notifications from repository
        //        .Where(n => n.IsRead == false) // Only unread notifications
        //        .OrderByDescending(n => n.CreatedAt) // Order by latest
        //        .Select(n => new
        //        {
        //            id = n.NotificationID,
        //            message = n.Message,
        //            timestamp = n.CreatedAt.Value.ToString("g") // Format timestamp (e.g., "MM/dd/yyyy hh:mm tt")
        //        })
        //        .ToList();

        //    return Json(notifications, JsonRequestBehavior.AllowGet);
        //}


        [HttpPost]
        public JsonResult SendMessage(int senderId, int recipientId, string content)
        {
            try
            {
                // Save the message directly using the repository
                userRepository.SendMessage(senderId, recipientId, content);

                // Return a success response
                return Json(new { success = true, message = "Message sent successfully!" });
            }
            catch (Exception ex)
            {
                // Handle errors
                return Json(new { success = false, message = "Failed to send message: " + ex.Message });
            }
        }

        public ActionResult Messages()
        {
            var messages = userRepository.GetAllMessages();
            return View(messages);
        }

        [HttpPost] // --> update appointment
        public virtual ActionResult UpdateAppointment(int appointmentid, string status)
        {
            try
            {
                // Get the repository instance
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                var appoint = new Appointment();
                appoint.Status = status;
                appoint.ModifiedDate = DateTime.Now;
                appoint.AppointmentID = appointmentid;
                usersRepo.UpdateAppointStatus(appoint);

                GetPatientEmails(status, appointmentid);

                // Return success response
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                // Log the error (optional)
                // Log.Error("Error deleting service", ex);

                // Return error response
                return Json(new { success = false, error = "An error occurred while updating. Please try again later." });
            }
        }


        public ActionResult GetPatientEmails(string type, int appointmentid)  //-> save email Add and Generate/Save code
        {

            try
            {
                //--> insert email and generated code
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                var emails = usersRepo.GetPatientsEmail(type, appointmentid);

                var sendemail = "";
                foreach (var email in emails)
                {
                    sendemail = SendEmail(email.to, email.subject, email.body);

                }

                if (sendemail == "success")
                {
                    return Json(new { success = true });
                }
                else
                { return Json(new { success = false }); }
            }
            catch (Exception e)
            { return Json(new { success = false, error = e.Message }); }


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

        public JsonResult GetServicesAppoint()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetServiceAppoint().ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

    }
}