using System;
using System.Collections.Generic;
using System.Linq;
using DentalDDC.Repositories;
using System.Web;
using System.Web.Mvc;
using DentalDDC.Model;
using DentalDDC.Models;
using DentalDDC.Library.Security;
using DentalDDC.Core;
using static DentalDDC.Controllers.SharedController;
using System.Configuration;
using System.Net.Mail;
using System.Net;
using System.Web.Services.Description;
using System.Security.AccessControl;


namespace DentalDDC.Controllers
{
    public class PatientController : Controller
    {
        private readonly UserRepository userRepository = new UserRepository();
        // GET: Patient
        public ActionResult Index()
        {
            ViewBag.Services = GetServices();

            if (AppState.CurrentState != null)
            {
                if (LoadState(AppState.CurrentState.userid))
                {
                    return View();
                }
                else
                {
                    return View();
                }
            }
            else
            {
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
                        DateTime birthday = det.Birthday ?? DateTime.MinValue; // Handle nullable DateTime
                        AppState.LoadState(det.UserID, det.FirstName, det.LastName, det.EmailAddress, det.Password, Convert.ToInt32(det.AccessID), "", "", det.PhoneNumber, birthday);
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

        private List<Model.Service> GetServices()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            return usersRepo.GetServices().ToList();
        }
        private List<User> GetDentists()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            return usersRepo.GetDentists();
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

        public ActionResult PatientDashboard()
        {
            int userid = AppState.CurrentState.userid;

            ViewBag.ServiceCounts = userRepository.GetServiceCounts(userid);
            ViewBag.ToothStatusCounts = userRepository.CountToothStatus(userid);
            ViewBag.TodayAppointments = userRepository.GetAppointmentsForToday(userid);
            return View();
        }
        public ActionResult Booking()
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var data = usersRepo.GetAppointments(AppState.CurrentState.userid, 0).Where(x=>x.status=="Installment").ToList();
            ViewBag.Appointments = data;

            ViewBag.Services = GetServices().Where(x => x.Duration > 0); // Retrieve services for the view
            ViewBag.Dentists = GetDentists(); // Retrieve dentists for the view
            var users = userRepository.GetUserByUserID(AppState.CurrentState.userid).FirstOrDefault();
            ViewBag.User = users;
            return View();
        }

        [HttpPost]
        public ActionResult SubmitPatientInfo(int userid, string firstname, string lastname, string phonenumber, DateTime birthday)
        {
            var user = userRepository.GetUserByUserID(userid).FirstOrDefault();

            if (user != null)
            {
                user.FirstName = AppState.CurrentState.firstname;

                user.LastName = AppState.CurrentState.lastname;
                user.PhoneNumber = AppState.CurrentState.phonenumber;
                user.Birthday = AppState.CurrentState.birthday;
                return Json(new { success = true });

            }
            else
            {
                return Json(new { success = false });
            }


        }

        public int SavePayment(string saveType, string referenceid, string status, int amount, int appointmentid, string paymentmethod)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var payment = new Payment();

            if (saveType == "new")
            {
                payment.PaymentStatus = status;
                payment.ReferenceID = referenceid;
                payment.Amount = Convert.ToInt32(amount);
                AppState.CurrentState.referenceid = referenceid;
                AppState.CurrentState.paymentstatus = status;
                payment.CreatedDate = DateTime.Now;
                payment.AppointmentID = appointmentid;
                payment.PaymentMethod = paymentmethod;
                payment.CreatedBy = AppState.CurrentState.userid; //--> created the payment

                usersRepo.InsertPayment(payment);  //--> insert initial to payments table
            }
            else //--> update payment per reference id IF paid
            {
                var paymentid = usersRepo.GetPaymentByRefID(referenceid);  //--> get the payment ID per reference no.
                var appointid = usersRepo.GetAppointmentIDByRefID(referenceid); //--> get the appoinment ID per reference no.
                payment.PaymentID = paymentid;
                payment.PaymentStatus = status;
                payment.ReferenceID = referenceid;
                payment.PaymentMethod = paymentmethod;
                AppState.CurrentState.referenceid = "";
                AppState.CurrentState.paymentstatus = "";
                payment.ModifiedDate = DateTime.Now;
                payment.AppointmentID = appointid;
                payment.CreatedBy = AppState.CurrentState.userid; //--> created the payment

                usersRepo.UpdatePayment(payment);  //--> update payment by ref id
            }
            return Convert.ToInt32(payment.AppointmentID); //--> appointment for update
        }

        public int SaveAppointment(string savetype, string status, int amount, int userid, int dentistid, int appointmentid, string checkIn, string checkOut, string paymentMethod)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            var appoint = new Appointment(); //--> calling of table, will also call columns

            if (savetype == "new")
            {
                appoint.UserID = userid;
                appoint.DoctorID = dentistid;
                appoint.Amount = Convert.ToInt32(amount);
                appoint.Status = "Pending";
                appoint.CreatedDate = DateTime.Now;

                usersRepo.InsertAppointment(appoint); //--> insert initial to appointment table
            }
            else
            {
                DateTime startDateTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + checkIn);
                DateTime endDateTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd") + " " + checkOut);
                var checkAppoint = usersRepo.GetAppointmentsByAppointmentID(appointmentid);//--> get existing appointment and change status

                foreach (var appt in checkAppoint)
                {

                    appoint.CheckIn = (checkIn != "") ? Convert.ToDateTime(startDateTime) : appt.CheckIn; //--> if not blank, save new, else retain
                    appoint.CheckOut = (checkOut != "") ? Convert.ToDateTime(endDateTime) : appt.CheckOut;


                    if (status == "paid") //--> if paid, 
                    {
                        if (appt.Status == "Pending") //--> for reservation online
                        {
                            appoint.Status = "Confirmed";
                        }
                        else //-->completed
                        {
                            appoint.Status = "Completed";
                            if (paymentMethod == "online")
                            {
                                var payAmount = usersRepo.GetPaymentAmountByAppointmentID(appointmentid);  //--> get the payment ID per reference no.
                                appoint.Amount = payAmount; //--> basehan sa online payment since bawal installment sa online
                            }
                            else
                            {
                                appoint.Amount = amount; //--> kung ano ung binato na amount
                            }

                        }
                    }
                    else //--> installment
                    {
                        appoint.Status = "Installment";
                        appoint.Amount = (appt.Amount >500) ? appt.Amount : amount; //--> if existing amount is bigger than 500 (res fee), as is amount, else change amount to new amount
                    }
                    appoint.ModifiedDate = DateTime.Now;
                    appoint.AppointmentID = Convert.ToInt32(appointmentid);
                    usersRepo.UpdateAppointStatus(appoint); //--> insert initial to appointment table
                }

            }
            return appoint.AppointmentID; //--> after insert and update, return id

        }

        [HttpPost]
        public ActionResult SaveInstallment(int appointmentid, int dentistid, string date, string startTime, string endTime )
        {
            try
            {
                //-->> update appointment
                var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
                usersRepo.InsertHistoryAppointments(appointmentid); //--> insert history first

                var appoint = new Appointment(); //--> calling of table, will also call columns
                appoint.DoctorID = dentistid;
                appoint.Status = "Installment"; //-> matic confirmed, no need res fee
                appoint.ModifiedDate = DateTime.Now;
                appoint.AppointmentID = Convert.ToInt32(appointmentid);
                var checkAppoint = usersRepo.GetAppointmentsByAppointmentID(appointmentid);//--> get existing appointment and change status

                foreach (var appt in checkAppoint)
                {
                    appoint.Amount = appt.Amount; //--> if existing amount is bigger than 500 (res fee), as is amount, else change amount to new amount
                }                    
                usersRepo.UpdateAppointStatus(appoint); //--> update  to appointment table

                //--> update appointment details
                var check = usersRepo.GetAppointmentDetailsByAppointmentID(appointmentid);
                DateTime startDateTime = Convert.ToDateTime(date + " " + startTime);
                DateTime endDateTime = Convert.ToDateTime(date + " " + endTime);

                foreach (var data in check) //--> for each detail, change
                {
                    var appointD = new AppointmentDetail();
                    appointD.AppointmentDetailID = Convert.ToInt32(data.AppointmentDetailID);
                    appointD.AppointmentStart = startDateTime;
                    appointD.AppointmentEnd = endDateTime;
                    usersRepo.UpdateAppointmentDetails(appointD); //--> update appointment date time of details
                }
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        [HttpPost]  //--> get
        public virtual ActionResult CheckAvailability(string date, string startTime, string endTime, int dentistId)
        {

            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();
            // Convert date and time to DateTime objects
            DateTime startDateTime = Convert.ToDateTime(date + " " + startTime);
            DateTime endDateTime = Convert.ToDateTime(date + " " + endTime);

            // Get the current user's ID
            int userid = AppState.CurrentState.userid; // Assuming you have a way to get the current user's ID

            // SQL query to check for overlapping appointments


            var existingAppointments = usersRepo.CheckAppoinmentByTime(dentistId, startDateTime.ToString(), endDateTime.ToString(), AppState.CurrentState.userid).ToString(); // Pass the userid
        


            // Return JSON result indicating availability
            return Json(new { success = true, error = existingAppointments });
        }

        public void SaveAppointmentDetails(string saveType, string date, string startTime, string endTime, int appointmentid, string serviceID)
        {
            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            var appointD = new AppointmentDetail();
            DateTime startDateTime = Convert.ToDateTime(date + " " + startTime);
            DateTime endDateTime = Convert.ToDateTime(date + " " + endTime);
            if (saveType == "new")
            {

                appointD.AppointmentID = Convert.ToInt32(appointmentid);
                appointD.AppointmentStart = startDateTime;
                appointD.AppointmentEnd = endDateTime;
                appointD.ServiceID = Convert.ToInt32(serviceID);

                usersRepo.InsertAppointmentDetails(appointD); //--> insert serviceID, start and end time
            }
            else//--> additional details upon final payment
            {
                if (serviceID != "")
                {
                    foreach (var service in serviceID.Split(','))
                    {
                        var check = usersRepo.GetAppointmentDetails(appointmentid, Convert.ToInt32(service));
                        if (check == 0)
                        {
                            appointD.AppointmentID = Convert.ToInt32(appointmentid);
                            appointD.AppointmentStart = startDateTime; //--> check out
                            appointD.AppointmentEnd = endDateTime;

                            appointD.ServiceID = Convert.ToInt32(service);  //--> service should be per row\
                            usersRepo.InsertAppointmentDetails(appointD); //--> insert serviceID, start and end time
                        }
                    }
                }
            }


        }

        [HttpPost]
        public ActionResult SubmitPaymentReservation(int userid, int dentistid, int amount, string referenceid, string status, int serviceID, string date, string startTime, string endTime)
        {

            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            try
            {
                string startDateTime = Convert.ToDateTime(date + " " + startTime).ToString();
                string endDateTime = Convert.ToDateTime(date + " " + endTime).ToString();
                //--> save appointment and details first
                var appointmentid = SaveAppointment("new", status, amount, userid, dentistid, 0, startDateTime, endDateTime, "online"); //-->appointmentid is 0 kasi reservation
                SaveAppointmentDetails("new", date, startTime, endTime, appointmentid, serviceID.ToString());//--> Save Appointment Details

                SavePayment("new", referenceid, status, amount, appointmentid, "Online"); //-> save payment for appointmentid

                //GetPatientEmails("Reservation", appointmentid);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false });
            }


        }


        [HttpPost]
        public ActionResult SubmitPaymentByCash(int userid, int totalAmount, int amount, int appointmentid, string checkin, string checkout, string serviceid, string paymentstatus)
        {//--> status is paid (fully), or installment

            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            try
            {
                var appointmentid2 = SaveAppointment("update", paymentstatus, totalAmount, userid, 0, appointmentid, checkin, checkout, "cash"); //-->appointmentid is from UI
                SaveAppointmentDetails("add", DateTime.Now.ToString("yyyy-MM-dd"), checkin, checkout, appointmentid, serviceid.TrimStart(',').ToString());//--> Save Appointment Details

                SavePayment("new", "0", "paid", amount, appointmentid, "Cash"); //-> save payment for appointmentid

                GetPatientEmails("Completed", appointmentid);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false });
            }


        }

        [HttpPost]
        public ActionResult SubmitPaymentByOnline(int userid, int amount, int appointmentid, string referenceid, string status, string checkin, string checkout, string serviceid)
        {

            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            try
            {
                var appointmentid2 = SaveAppointment("update", status, amount, userid, 0, appointmentid, checkin, checkout, "online"); //-->appointmentid is from UI
                SaveAppointmentDetails("add", DateTime.Now.ToString("yyyy-MM-dd"), checkin, checkout, appointmentid, serviceid.TrimStart(',').ToString());//--> Save Appointment Details

                SavePayment("new", referenceid, status, amount, appointmentid, ""); //-> save payment for appointmentid

                //GetPatientEmails("Completed", appointmentid);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false });
            }


        }

        //--> check if payment online is done
        [HttpPost]
        public ActionResult UpdatePayment(string saveType, string referenceid, string status, string paymentmethod)
        {

            var usersRepo = DentalDDCFactory.UserFactory.GetUserRepository();

            try
            {

                var appointmentid = SavePayment("update", referenceid, status, 0, 0, paymentmethod); //--> get the appointment id of the resevation
                var appointmentid2 = SaveAppointment("update", status, 0, 0, 0, appointmentid, "", "", "online"); //-->appointmentid is 0 kasi reservation

                if (status == "paid")
                {
                    if (saveType == "reservation")
                    {
                        GetPatientEmails("Confirmed", appointmentid);
                    }
                    else
                    {
                        GetPatientEmails("Completed", appointmentid);
                    }
                }



                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false });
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

        

    }
}