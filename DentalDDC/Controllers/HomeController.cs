using DentalDDC.Core;
using DentalDDC.Library.Security;
using DentalDDC.Model;
using DentalDDC.Repositories;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Services.Description;
using static DentalDDC.Controllers.SharedController;

namespace DentalDDC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (AppState.CurrentState != null)
            {
                if (LoadState(AppState.CurrentState.userid))
                {
                    var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                    var service = usersRepo.GetServices().Where(x => x.Duration > 0).ToList();
                    foreach (var s in service)
                    {
                        s.Image = ImageToBase64(s.Image);
                        s.ButtonImage = ImageToBase64(s.ButtonImage);
                    }
                    ViewBag.Services = service;
                    return View();
                }
                else
                {
                    var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                    var service = usersRepo.GetServices().Where(x=>x.Duration>0).ToList();
                    foreach (var s in service)
                    {
                        s.Image = ImageToBase64(s.Image);
                        s.ButtonImage = ImageToBase64(s.ButtonImage);
                    }
                    ViewBag.Services = service;
                    return View();
                }
            }
            else
            {
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                var service = usersRepo.GetServices().Where(x => x.Duration > 0).ToList();

                foreach (var s in service)
                {
                    s.Image = ImageToBase64(s.Image);
                    s.ButtonImage = ImageToBase64(s.ButtonImage);
                }
                ViewBag.Services = service;
                return View();
            }
        }

        public static bool LoadState(int userid)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            var details = usersRepo.GetUserByUserID(userid).ToList();
            try
            {
                if (details.Count > 0)
                {
                    foreach (var det in details)
                    {
                        DateTime birthday = det.Birthday ?? DateTime.MinValue; 
                        AppState.LoadState(det.UserID, det.FirstName, det.LastName, det.EmailAddress, "", Convert.ToInt32(det.AccessID), "", "", det.PhoneNumber, birthday);
                    }
                    return true;
                }
                else
                {
                    AppState.LoadState(0, "", "", "", "", 0, "", "", "", DateTime.MinValue);
                    return true;
                }
            }
            catch
            {
                AppState.LoadState(0, "", "", "", "", 0, "", "", "", DateTime.MinValue);
                return true;
            }
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult SignUp()
        {
            return View();
        }

      
        [HttpPost]  // --> get
        public virtual ActionResult LoginUser(string email, string password)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            
            var checkUser = usersRepo.GetUserByEmailPass(email, password).FirstOrDefault(); // --> check if existing, get details
            if (checkUser != null) // --> existing
            {
                LoadState(checkUser.UserID);
                if (checkUser.AccessID == 2) // --> user
                {
                    return Json(new { success = true, error = "User" });
                }
                else
                {
                    return Json(new { success = true, error = "Admin" });
                }
            }
            else
            {
                return Json(new { success = false, error = "Email doesn't exist." });

            }
        }

        [HttpGet]
        public JsonResult CheckCurrentUser()
        {
            //var currentState = DentalDDC.Library.Security.AppState.CurrentState;
            var currentState = AppState.CurrentState;


            if (currentState != null)
            {

                return Json(new { isLoggedIn = true, accessID = currentState.accessID }, JsonRequestBehavior.AllowGet);
            }

            else
            {
                return Json(new { isLoggedIn = false, accessID = 0 }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]  //--> insert user
        public virtual ActionResult SubmitUser(string saveType, string firstname, string lastname, string email, string password, int accessID)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var user = new User(); // --> calling of table, will also call columns
            user.FirstName = firstname;
            user.LastName = lastname;
            user.EmailAddress = email;
            byte[] pass = Encoding.ASCII.GetBytes(password);
            user.Password = pass;
            user.AccessID = accessID;
            user.IsActive = true; 

            var checkUser = usersRepo.GetUserByEmail(email).FirstOrDefault(); // --> check if existing
            if (checkUser == null)
            {
                if (saveType == "submit")
                {
                    user.CreatedDate = DateTime.Now;
                    usersRepo.Insert(user);
                }
                return Json(new { success = true });
            }
            else // --> existing
            {
                if (saveType == "submit") // --> submit (new), all existing is error
                {
                    return Json(new { success = false, error = "Email already exists." });
                }
                else
                {
                    // --> for update
                    user.ModifiedDate = DateTime.Now;
                    user.UserID = checkUser.UserID;
                    usersRepo.Update(user);
                    return Json(new { success = true });
                }

            }
        }

        [HttpPost]  // --> check email forgot password
        public virtual ActionResult CheckEmail(string email)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var user = new User(); // --> calling of table, will also call columns
            user.EmailAddress = email;

            var checkUser = usersRepo.GetUserByEmail(email).FirstOrDefault(); // --> check if existing
            if (checkUser == null) // --> if not exist null
            {
                return Json(new { success = false, error = "Email does not exist." });
            }
            else // --> existing
            {
                return Json(new { success = true });

            }
        }


        [HttpPost]  // --> insert
        public virtual ActionResult SubmitForgot(string email, string password)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var user = new User(); // --> calling of table, will also call columns
            user.EmailAddress = email;
            byte[] pass = Encoding.ASCII.GetBytes(password);
            user.Password = pass;

            var checkUser = usersRepo.GetUserByEmail(email).FirstOrDefault(); // --> check if existing email
            if (checkUser != null)
            {
                // --> for update
                user.ModifiedDate = DateTime.Now;
                user.UserID = checkUser.UserID;
                usersRepo.UpdateForgot(user);


            }
            return Json(new { success = true });
        }

        [HttpPost]
        public virtual ActionResult LogOutUser()
        {
            LoadState(0);
            return Json(new { success = true });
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
        public JsonResult GetServiceByID(int id)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetServicesByID(id).ToList();
            foreach (var s in data)
            {
                s.Image = ImageToBase64(s.Image);
                s.ButtonImage = ImageToBase64(s.ButtonImage);
            }

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetProfilePicture(int id)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetUserByUserID(id).ToList();
            foreach (var s in data)
            {
               s.ProfilePicture = ImageToBase64(s.ProfilePicture);
            }

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        public JsonResult GetScheduleByUserID(int id)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetScheduleByUserID(id).ToList();

            return new JsonResult
            {
                Data = data,
                JsonRequestBehavior = JsonRequestBehavior.AllowGet
            };


        }

        [HttpPost]
        public virtual ActionResult SendOTP(string type, string email)  // --> save email add and generate/save code
        {

            // --> insert email and generated code
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            // --> generate otp code
            Random random = new Random();
            var otpcode = random.Next(999999).ToString("D6"); // --> fixing code to 6 digits
            OTP oTP = new OTP();
            oTP.Email = email;
            oTP.OTPCode = otpcode; 

            var checkUser = usersRepo.GetOTPByEmailAdd(email).FirstOrDefault(); // --> check if existing
            if (checkUser == null)
            {
                // --> confirm, if not exists, insert
                usersRepo.OTPInsert(oTP);
            }
            else
            {
                // --> if exists, update
                usersRepo.OTPUpdate(oTP);

            }
            // --> then send email using OTP above

            try
            {
                var sendemail = SendEmail(email, "OTP Verification", "Hi. This is you OTP Code: " + otpcode + " .");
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

        public ActionResult GetPatientEmails(string type, int appointmentid)  // --> save email add and generate/save code
        {

            try
            {
                // --> insert email and generated code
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
            pass = ConfigurationManager.AppSettings["GooglePass"];  // --> get add key from Web.Config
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

        [HttpPost]
        public JsonResult SendContactMessage(string name, string email, string message)
        {
            string recipient = ConfigurationManager.AppSettings["EmailFrom"];
            string subject = "New Inquiry: " + name;
            string body = $"You have a new message from the Book with DDC website:\n\n" +
                          $"Name: {name}\n" +
                          $"Email: {email}\n" +
                          $"Message: {message}";

            string result = SendEmail(recipient, subject, body);

            if (result == "success")
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, error = result });
            }
        }

        [HttpPost]
        public virtual ActionResult ConfirmOTP(string userotpcode, string email) // --> parameters inputted ng users
        {
            // --> check DB for otp saved based on user's email
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var checkUser = usersRepo.GetOTPByEmailAdd(email).FirstOrDefault(); // --> check if existing
            if (checkUser != null)
            {
                // --> confirm, checkUser (from table) vs otpcode (user input)
                if (checkUser.OTPCode == userotpcode)
                {
                    return Json(new { success = true }); 
                }
                else
                {
                    return Json(new { success = false, error = "OTP doesn't match." });
                }
            }
            else
            {
                return Json(new { success = false, error = "OTP doesn't exist." });

            }
        }
    }
}