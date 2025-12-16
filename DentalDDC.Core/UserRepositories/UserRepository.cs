using DentalDDC.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web;

namespace DentalDDC.Repositories
{
    public class UserRepository
    {
        DentalDDCDataContext conn = new DentalDDCDataContext(ConfigurationManager.ConnectionStrings["SQL_DENTALConnectionString"].ConnectionString);


        public List<User> GetUser()
        {

            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users);
            return conn.Users.ToList();   //--> select * from users
        }

        public List<User> GetDentists()
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users);
            return conn.Users.Where(x => x.AccessID == 4).ToList(); // --> select users with AccessID 4
        }


        public List<User> GetUserByEmail(string emailaddress)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users);
            return conn.Users.Where(x => x.EmailAddress == emailaddress).ToList();  //--> select * from users where emailaddress=emailaddress

        }
        public List<User> GetUserByEmailPass(string emailaddress, string password)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users);
            return conn.Users.Where(x => x.EmailAddress == emailaddress && x.Password == Encoding.ASCII.GetBytes(password) && x.IsActive == true).ToList();

        }

        public List<User> GetUserByUserID(int userid)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users);
            return conn.Users.Where(x => x.UserID == userid).ToList();

        }

        public List<DentalChart> GetToothByToothNumber(string toothNumber, int userid)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.DentalCharts);
            return conn.DentalCharts.Where(x => x.ToothNumber == toothNumber && x.UserID == userid).ToList();  //--> select * from users where emailaddress=emailaddress

        }

        public void Insert(User user)
        {
            conn.Users.InsertOnSubmit(user);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users);

        }
        public void Update(User user)
        {
            //var record = conn.Users.Where(x=>x.UserID==user.UserID).FirstOrDefault();
            var record = conn.Users.FirstOrDefault(x => x.UserID == user.UserID);

            if (record != null)
            {
                // Basic personal info fields
                record.FirstName = user.FirstName;
                record.LastName = user.LastName;
                record.EmailAddress = user.EmailAddress;
                record.Password = user.Password;
                record.ProfilePicture = user.ProfilePicture;

                record.PhoneNumber = user.PhoneNumber;
                record.Birthday = user.Birthday;
                record.GuardianName = user.GuardianName;
                record.GuardianPhoneNumber = user.GuardianPhoneNumber;
                record.Sex = user.Sex;
                record.Address = user.Address;
                record.CivilStatus = user.CivilStatus;
                record.Occupation = user.Occupation;

                // Medical history fields
                record.Anemia = user.Anemia;
                record.Diabetes = user.Diabetes;
                record.Hepatitis = user.Hepatitis;
                record.Asthma = user.Asthma;
                record.AbnormalHeartCondition = user.AbnormalHeartCondition;
                record.AbnormalBleeding = user.AbnormalBleeding;
                record.RheumaticHeartDisease = user.RheumaticHeartDisease;
                record.HeartMurmur = user.HeartMurmur;
                record.HighBloodPressure = user.HighBloodPressure;
                record.BloodPressure = user.BloodPressure;
                record.Allergies = user.Allergies;
                record.Penicillin = user.Penicillin;
                record.LocalAnesthetic = user.LocalAnesthetic;
                record.TakingMedicine = user.TakingMedicine;
                record.MedicineDetails = user.MedicineDetails;
                record.UnderPhysicianCare = user.UnderPhysicianCare;
                record.PhysicianName = user.PhysicianName;
                record.PhysicianPhoneNumber = user.PhysicianPhoneNumber;
                record.EmergencyContactPerson = user.EmergencyContactPerson;
                record.EmergencyContactAddress = user.EmergencyContactAddress;
                record.EmergencyContactPhoneNumber = user.EmergencyContactPhoneNumber;

                record.ModifiedBy = user.ModifiedBy;
                record.ModifiedDate = DateTime.Now;
                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users.Where(x => x.UserID == user.UserID).FirstOrDefault());
            }
        }

        public void UpdateAdmin(User user)
        {
            //var record = conn.Users.Where(x=>x.UserID==user.UserID).FirstOrDefault();
            var record = conn.Users.FirstOrDefault(x => x.UserID == user.UserID);

            if (record != null)
            {
                record.FirstName = user.FirstName;
                record.LastName = user.LastName;
                record.EmailAddress = user.EmailAddress;
                record.ProfilePicture = user.ProfilePicture;
                record.PhoneNumber = user.PhoneNumber;
                record.AccessID = user.AccessID;

                record.ModifiedBy = user.ModifiedBy;
                record.ModifiedDate = DateTime.Now;
                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users.Where(x => x.UserID == user.UserID).FirstOrDefault());
            }
        }


        public void UpdateForgot(User user)
        {
            var record = conn.Users.Where(x => x.UserID == user.UserID).FirstOrDefault();
            record.Password = user.Password;
            record.ModifiedDate = DateTime.Now;
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Users.Where(x => x.UserID == user.UserID).FirstOrDefault());

        }

        public List<Service> GetServices()
        {
            var services = conn.Services.ToList();
            return services;
        }


        public List<Service> GetServicesByID(int id)
        {
            var services = conn.Services.Where(x => x.ServiceID == id).ToList();
            return services;
        }


        public void OTPInsert(OTP otp)
        {
            conn.OTPs.InsertOnSubmit(otp);
            conn.SubmitChanges();

        }

        public void OTPUpdate(OTP otp)
        {
            var record = conn.OTPs.Where(x => x.Email == otp.Email).FirstOrDefault();
            record.OTPCode = otp.OTPCode;

            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.OTPs.Where(x => x.Email == otp.Email).FirstOrDefault());

        }

        public List<OTP> GetOTPByEmailAdd(string emailaddress)
        {
            return conn.OTPs.Where(x => x.Email == emailaddress).ToList();

        }

        public List<usp_GetAppointmentsResult> GetAppointments(int userid, int appointmentid)
        {
            var appointments = conn.usp_GetAppointments(userid, appointmentid).ToList();
            return appointments;
        }

        public List<Appointment> GetAppointmentsByAppointmentID( int appointmentid)
        {
            var appointments = conn.Appointments.Where(x=>x.AppointmentID==appointmentid).ToList();
            return appointments;
        }


        public string GetAccessType(int accessID)
        {
            var access = conn.Accesses.FirstOrDefault(a => a.AccessID == accessID);
            return access != null ? access.Name : "Unknown";
        }

        public List<DentalChart> GetDentalChartByUserID(int userID)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.DentalCharts);
            return conn.DentalCharts.Where(x => x.UserID == userID).ToList();
        }

        public List<Schedule> GetScheduleByUserID(int userID)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Schedules);
            return conn.Schedules.Where(x => x.UserID == userID).ToList();
        }
        public int GetScheduleByUserIDDay(int userID, string scheduleDay)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Schedules);
            return conn.Schedules.Where(x => x.UserID == userID && x.ScheduleDay == scheduleDay)
                .Select(x => x.ScheduleID).FirstOrDefault();
        }
        public void InsertSchedule(Schedule schedule)
        {
            conn.Schedules.InsertOnSubmit(schedule);
            conn.SubmitChanges();

        }

        public void UpdateSchedule(Schedule schedule)
        {
            var record = conn.Schedules.FirstOrDefault(x => x.ScheduleID == schedule.ScheduleID);
            if (record != null)
            {
                record.ScheduleDay = schedule.ScheduleDay;
                record.ScheduleStart = schedule.ScheduleStart;
                record.ScheduleEnd = schedule.ScheduleEnd;

                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Schedules.Where(x => x.ScheduleID == schedule.ScheduleID).FirstOrDefault());
            }
        }

        public void DeleteSchedule(int scheduleID)
        {
            var record = conn.Schedules.FirstOrDefault(x => x.ScheduleID == scheduleID);
            if (record != null)
            {
                conn.Schedules.DeleteOnSubmit(record);
                conn.SubmitChanges();
            }
        }

        public void Insert(Service service)
        {
            throw new NotImplementedException();
        }

        public void Update(Service service)
        {
            throw new NotImplementedException();
        }

        public List<usp_GetPatientsResult> GetPatients()
        {
            var patients = conn.usp_GetPatients().ToList();
            return patients;
        }

        public List<usp_GetPatientsByIDResult> GetPatientsByID(int userid)
        {
            var patients2 = conn.usp_GetPatientsByID(userid).ToList();
            return patients2;
        }

        public List<usp_GetDentistScheduleResult> GetAdmins( string filter)
        {
            var admins = conn.usp_GetDentistSchedule(filter).ToList();
            return admins;
        }

        public List<usp_GetDentistScheduleByIDResult> GetAdminsByID(int userid)
        {
            var admins2 = conn.usp_GetDentistScheduleByID(userid).ToList();
            return admins2;
        }

        public List<usp_GetDentalChartByIDResult> GetDentalChartByID(int entryid)
        {
            var dentalchart = conn.usp_GetDentalChartByID(entryid).ToList();
            return dentalchart;
        }

        public void InsertServices(Service services)
        {
            conn.Services.InsertOnSubmit(services);
            conn.SubmitChanges();

        }

        public void UpdateServices(Service services)
        {
            var record = conn.Services.FirstOrDefault(x => x.ServiceID == services.ServiceID);
            if (record != null)
            {
                record.Title = services.Title;
                record.Description = services.Description;
                record.Price = services.Price;
                record.Duration = services.Duration;
                record.ButtonImage = services.ButtonImage;
                record.Image = services.Image;
                record.ModifiedDate = DateTime.Now;

                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Services.Where(x => x.ServiceID == record.ServiceID).FirstOrDefault());
            }
        }

        public void DeleteService(int serviceId)
        {
            var serviceToDelete = conn.Services.FirstOrDefault(x => x.ServiceID == serviceId);

            if (serviceToDelete != null)
            {
                conn.Services.DeleteOnSubmit(serviceToDelete);
                conn.SubmitChanges();
            }
        }

        public void DeleteAdmin(int userid)
        {
            var adminToDelete = conn.Users.FirstOrDefault(x => x.UserID == userid);

            if (adminToDelete != null)
            {
                conn.Users.DeleteOnSubmit(adminToDelete);
                conn.SubmitChanges();
            }
        }

        public void DeletePatient(int userid)
        {
            var patientToDelete = conn.Users.FirstOrDefault(x => x.UserID == userid);

            if (patientToDelete != null)
            {
                conn.Users.DeleteOnSubmit(patientToDelete);
                conn.SubmitChanges();
            }
        }

        public void InsertDentalChart(DentalChart entry)
        {
            conn.DentalCharts.InsertOnSubmit(entry);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.DentalCharts);

        }

        public void UpdateDentalChart(DentalChart entry)
        {
            var record = conn.DentalCharts.Where(x => x.EntryID == entry.EntryID).FirstOrDefault();
            if (record != null)
            {
                record.ToothNumber = entry.ToothNumber;
                record.ToothStatus = entry.ToothStatus;
                record.LastUpdated = entry.LastUpdated;
                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.DentalCharts.Where(x => x.EntryID == record.EntryID).FirstOrDefault());
            }

        }

        public void InsertPayment(Payment payment)
        {
            conn.Payments.InsertOnSubmit(payment);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Payments);
           
        }

        public void UpdatePayment(Payment payment)
        {
            var record = conn.Payments.FirstOrDefault(x => x.PaymentID == payment.PaymentID);
            if (record != null)
            {
                record.PaymentStatus = payment.PaymentStatus;
                record.PaymentMethod = payment.PaymentMethod;

                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Payments.Where(x => x.PaymentID == record.PaymentID).FirstOrDefault());
            }

        }


        public int GetPaymentByRefID(string referenceid)
        {

            int id = Convert.ToInt32(conn.Payments.Where(x => x.ReferenceID == referenceid).Select(x => x.PaymentID).FirstOrDefault());
            return Convert.ToInt32(id);
        }

        public int GetAppointmentIDByRefID(string referenceid)
        {

            int id = Convert.ToInt32(conn.Payments.Where(x => x.ReferenceID == referenceid).Select(x => x.AppointmentID).FirstOrDefault());
            return Convert.ToInt32(id);
        }

        public List<AppointmentDetail> GetAppointmentDetailsByAppointmentID(int appointmentid)
        {
            return conn.AppointmentDetails.Where(x => x.AppointmentID == appointmentid).ToList();
        }

        public int GetAppointmentDetails(int appointmentid, int serviceID)
        {

            int count = conn.AppointmentDetails.Where(x => x.AppointmentID == appointmentid && x.ServiceID==serviceID).Count();
            return count;
        }

        public int GetPaymentAmountByAppointmentID(int appointmentid)
        {

            return Convert.ToInt32(conn.usp_GetPaymentAmount(appointmentid).Select(x=>x.Amount).FirstOrDefault());
        }

        public int InsertAppointment(Appointment appointment)
        {
            conn.Appointments.InsertOnSubmit(appointment);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Appointments);
            return appointment.AppointmentID; //--> return new id
        }

        public void InsertAppointmentDetails(AppointmentDetail appointmentdet)
        {
            conn.AppointmentDetails.InsertOnSubmit(appointmentdet);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.AppointmentDetails);

        }

        public void UpdateAppointmentDetails(AppointmentDetail appointmentdet)
        {
            var record = conn.AppointmentDetails.Where(x => x.AppointmentDetailID == appointmentdet.AppointmentDetailID).FirstOrDefault();
            record.AppointmentStart = appointmentdet.AppointmentStart;
            record.AppointmentEnd = appointmentdet.AppointmentEnd;
            record.AppointmentDetailID = appointmentdet.AppointmentDetailID;
         
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues,
                conn.AppointmentDetails.Where(x => x.AppointmentDetailID == appointmentdet.AppointmentDetailID).FirstOrDefault());

        }

        public void InsertHistoryAppointments(int appointmentid)
        {
            conn.usp_InsertHistoryAppointments(appointmentid);
        }


        public int CheckAppoinmentByTime(int dentistid, string startdate, string enddate, int userid)
        {
            var appointments = conn.usp_CheckAppointments(dentistid, startdate, enddate, userid).Where(x=>x.countB>0).ToList(); //--> display all list that countB>0
            return appointments.Count(); //--> return count either 0 or 1
        }

        public void UpdateAppointStatus(Appointment appointment)
        {
            var record = conn.Appointments.Where(x => x.AppointmentID == appointment.AppointmentID).FirstOrDefault();
            record.Status = appointment.Status;
            if (appointment.Status =="Completed" || appointment.Status == "Installment") //--> pag hindi installment or paConfirm, edit, else as is
            {
                record.Amount = appointment.Amount;
            }
            record.ModifiedDate = DateTime.Now;
            if (appointment.CheckIn != null && appointment.CheckOut != null)
            {
                record.CheckIn = appointment.CheckIn; //--> if not blank, save new, else retain
                record.CheckOut = appointment.CheckOut;

            }

            record.DoctorID = appointment.DoctorID;
            record.Remarks = appointment.Remarks;

            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues,
                conn.Appointments.Where(x => x.AppointmentID == appointment.AppointmentID).FirstOrDefault());

        }
        public void UpdateAppointInstallment(Appointment appointment)
        {
            var record = conn.Appointments.Where(x => x.AppointmentID == appointment.AppointmentID).FirstOrDefault();
            record.Status = appointment.Status;
            record.ModifiedDate = DateTime.Now;
            record.DoctorID = appointment.DoctorID;
            record.Remarks = appointment.Remarks;

            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues,
                conn.Appointments.Where(x => x.AppointmentID == appointment.AppointmentID).FirstOrDefault());

        }

        public void DeleteDentalChart(int entryid)
        {
            var record = conn.DentalCharts.FirstOrDefault(x => x.EntryID == entryid);
            if (record != null)
            {
                conn.DentalCharts.DeleteOnSubmit(record);
                conn.SubmitChanges();
            }
        }

        // FOR CHARTS

        public int GetTotalActiveUsers()
        {
            return conn.Users.Count(x => x.IsActive == true);
        }

        public int GetTotalInactiveUsers()
        {
            return conn.Users.Count(x => x.IsActive == false);
        }

        // Get appointments depending on status count
        public int GetPendingAppointments()
        {
            return conn.Appointments.Count(x => x.Status == "Pending");
        }

        public int GetConfirmedAppointments()
        {
            return conn.Appointments.Count(x => x.Status == "Confirmed");
        }

        public int GetCompletedAppointments()
        {
            return conn.Appointments.Count(x => x.Status == "Completed");
        }

        public List<usp_GetTodaysAppointmentsResult> GetAppointmentsForToday(int userid)
        {
            var appointments = conn.usp_GetTodaysAppointments(userid).ToList();
            return appointments;
        }


        // Get total revenue
        public List<usp_GetTotalRevenueResult> GetTotalRevenue()
        {
            return conn.usp_GetTotalRevenue().ToList();
        }

        // Get services offered and their count
        public List<usp_GetServicesResult> GetServiceCounts(int? userid = null)
        {
            return conn.usp_GetServices(userid).ToList();
        }

        // Count tooth status of the patient
        public List<usp_CountToothStatusResult> CountToothStatus(int userid)
        {
            return conn.usp_CountToothStatus(userid).ToList();
        }

        // LANCE NOTIFS & MESSAGES

        // Insert a new notification
        //public void AddNotification(int userID, int accessID, string message)
        //{
        //    Notification notification = new Notification
        //    {
        //        UserID = userID,
        //        AccessID = accessID,  // 'Patient' or 'Doctor'
        //        Message = message,
        //        IsRead = false,
        //        CreatedAt = DateTime.Now
        //    };

        //    conn.Notifications.InsertOnSubmit(notification);
        //    conn.SubmitChanges();
        //}

        //Get unread notifications for a user
        //public List<Notification> GetUnreadNotifications(int userID, string emailaddress, string password, string accessID)
        //{
        //    var user = conn.Users.FirstOrDefault(x => x.EmailAddress == emailaddress
        //                                           && x.Password == password
        //                                           && x.IsActive == true);

        //    if (user == null)
        //    {
        //        return new List<Notification>(); // Return an empty list if user is not found
        //    }

        //    return conn.Notifications
        //               .Where(n => n.UserID == user.UserID && n.IsRead == false) // Assuming IsRead indicates unread status
        //               .ToList();
        //}


        // Mark notif ication as read
        //public void MarkAsRead(int notificationID)
        //{
        //    var notification = conn.Notifications.FirstOrDefault(n => n.NotificationID == notificationID);
        //    if (notification != null)
        //    {
        //        notification.IsRead = true;
        //        conn.SubmitChanges();
        //    }
        //}
        //public List<Notification> GetNotifications(int userID)
        //{
        //    return conn.Notifications.Where(n => n.UserID == userID).ToList();
        //}


        // ===========================
        // MESSAGE REPOSITORY METHODS
        // ===========================

        // Sending message  chuchuness
        public void SendMessage(int senderID, int receiverID, string content)
        {
            // Check if sender and receiver exist
            var sender = conn.Users.FirstOrDefault(x => x.UserID == senderID);
            var receiver = conn.Users.FirstOrDefault(x => x.UserID == receiverID);

            if (sender == null || receiver == null)
            {
                throw new Exception("Sender or receiver does not exist.");
            }

            // Create a new message object
            Message message = new Message
            {
                SenderID = senderID,
                ReceiverID = receiverID,
                Message1 = content,  // Use the correct property name based on your model
                Timestamp = DateTime.Now,
                IsRead = false,
                CreatedDate = DateTime.Now,
                ModifiedDate = DateTime.Now
            };

            // Insert the message into the database
            conn.Messages.InsertOnSubmit(message);  // LINQ to SQL method for insertion
            conn.SubmitChanges();  // Commit the changes to the database
        }


        // Insert a new Message into the database
        public void InsertMessage(Message message)
        {
            conn.Messages.InsertOnSubmit(message);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Messages);
        }

        // Retrieve all Messages
        public List<Message> GetAllMessages()
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Messages);
            return conn.Messages.ToList(); // --> SELECT * FROM Messages
        }

        // Retrieve Messages by a specific UserID (sender or receiver)
        public List<Message> GetMessagesByUserID(int userID)
        {
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Messages);
            return conn.Messages.Where(x => x.SenderID == userID || x.ReceiverID == userID).ToList();
        }

        // Update an existing Message (e.g., for status updates like 'Read')
        public void UpdateMessageStatus(int messageID, bool isRead)
        {
            var record = conn.Messages.FirstOrDefault(x => x.MessageID == messageID);

            if (record != null)
            {
                record.IsRead = isRead; // Example: Update message status
                record.ModifiedDate = DateTime.Now;

                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Messages.Where(x => x.MessageID == messageID).FirstOrDefault());
            }
        }

        // Delete a Message by MessageID
        public void DeleteMessage(int messageID)
        {
            var record = conn.Messages.FirstOrDefault(x => x.MessageID == messageID);

            if (record != null)
            {
                conn.Messages.DeleteOnSubmit(record);
                conn.SubmitChanges();
                conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.Messages);
            }
        }

        public List<usp_GetPatientEmailsResult> GetPatientsEmail(string emailType, int appointmentid)
        {

            return conn.usp_GetPatientEmails(emailType, appointmentid).ToList();
        }

        public int GetEmailNotifDates() //--> check count if emails were sent today
        {
            return conn.EmailNotifDates.Where(x => x.DateToday == DateTime.Now).Count();

        }
        public void InsertEmailDates(EmailNotifDate emailnotifdate)
        {
            conn.EmailNotifDates.InsertOnSubmit(emailnotifdate);
            conn.SubmitChanges();
            conn.Refresh(System.Data.Linq.RefreshMode.OverwriteCurrentValues, conn.EmailNotifDates);
        }

        public List<usp_GetServicesAppointResult> GetServiceAppoint()
        {
            return conn.usp_GetServicesAppoint().ToList();
        }

        public List<usp_SalesReportResult> GetSalesReport(string startdate, string enddate)
        {
            return conn.usp_SalesReport(startdate, enddate).ToList();
        }

        public List<usp_SalesReportByIDResult> GetSalesReportByID(int paymentid)
        {
            return conn.usp_SalesReportByID(paymentid).ToList();
        }

        public List<usp_AppointmentsReportResult> GetAppointmentsReport(string startdate, string enddate)
        {
            return conn.usp_AppointmentsReport(startdate, enddate).ToList();
        }

        public List<usp_AppointmentsReportByIDResult> GetAppointmentsReportByID(int appointmentid)
        {
            return conn.usp_AppointmentsReportByID(appointmentid).ToList();
        }
    }
}