using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DentalDDC.Models
{
    public class UserProfileViewModel
    {
        public int UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string Password { get; set; }
        public string ProfilePicture { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime Birthday { get; set; }
        public string GuardianName { get; set; }
        public string GuardianPhoneNumber { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public string Occupation { get; set; }
        public string CivilStatus { get; set; }

        // Medical history fields
        public bool Anemia { get; set; }
        public bool Diabetes { get; set; }
        public bool Hepatitis { get; set; }
        public bool Asthma { get; set; }
        public bool AbnormalHeartCondition { get; set; }
        public bool AbnormalBleeding { get; set; }
        public bool RheumaticHeartDisease { get; set; }
        public bool HeartMurmur { get; set; }
        public bool HighBloodPressure { get; set; }
        public string BloodPressure { get; set; }
        public bool Allergies { get; set; }
        public bool Penicillin { get; set; }
        public bool LocalAnesthetic { get; set; }
        public bool TakingMedicine { get; set; }
        public string MedicineDetails { get; set; }
        public bool UnderPhysicianCare { get; set; }
        public string PhysicianName { get; set; }
        public string PhysicianPhoneNumber { get; set; }
        public string EmergencyContactPerson { get; set; }
        public string EmergencyContactAddress { get; set; }
        public string EmergencyContactPhoneNumber { get; set; }

        // Schedule
        public string ScheduleDays { get; set; }
        public TimeSpan ScheduleStart { get; set; }
        public TimeSpan ScheduleEnd { get; set; }

        public List<DentalChartEntry> DentalChartEntries { get; set; }

        public bool IsMinor => DateTime.Now.Year - Birthday.Year < 18;

        public int AccessID { get; set; }
        public string AccessType { get; set; }

        // Apointment
        public string Status { get; set; }
        public string PaymentMethod { get; set; } // Add this property

        // Nested class for dental chart entries
        public class DentalChartEntry
        {
            public int EntryID { get; set; }
            public int UserId { get; set; }
            public int ToothNumber { get; set; }
            public string ToothStatus { get; set; }
            public DateTime LastUpdated { get; set; }
        }
    }
}
