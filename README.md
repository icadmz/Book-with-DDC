# Book with DDC: A Web-based Appointment Management System for Dominguez Dental Clinic

## 📝 Project Overview
**Book with DDC** is a full-stack appointment management system designed for Dominguez Dental Clinic. It streamlines clinic operations by providing specialized interfaces for patients, dentists, and administrative staff to manage schedules, dental records, and payments in one place.

### 📺 Demo & Walkthrough
* **Video Demo**: https://drive.google.com/file/d/1XWrFQ_I9jAaUrVp250F3I_ip7m5S8YUb/view
* **Live Demo Hosted via SmarterASP.NET Free Trial**: http://dominguezdental-001-site1.qtempurl.com/

## 🛠️ Technical Stack
* **Frontend:** Razor Views, Bootstrap, and CSS
* **Backend:** ASP.NET (C#)
* **Database:** SQL Server
* **Authentication:** Custom Role-Based Access Control (RBAC) with OTP Email Verification
* **Payment Integration:** PayMongo API (Mock Gateway)

## ✨ Key Features
* **Role-Based Dashboards:** Distinct functionalities for System Administrators, Dentists, Clinic Staff, and Patients.
* **Patient Appointment Booking:** Patients can schedule new services or "Next Visit" installments with automated dentist selection.
* **Clinical Dental Charts:** Exclusive access for dentists to manage and update patient-specific dental statuses.
* **Availability Management:** Dentists can set their own weekly work days and time ranges to prevent scheduling conflicts.
* **Automated Payments:** Integration with PayMongo for secure, non-refundable reservation fee processing.
* **Administrative Oversight:** Full control over service listings, patient records, and staff role assignments.

## ⚙️ Setup and Installation

### Prerequisites
* Windows 10/11 
* Visual Studio 2022/2026
* SQL Server Management Studio (SSMS) 20/22

### Application Setup
1. **Clone & Open**
   - Clone the repository and open `DentalDDC.sln` in **Visual Studio**.

2. **Database Initialization**
   - Open **SQL Server Management Studio**.
   - Create a new database named `SQL_DENTAL`.
   - Open the `SQL_DENTAL.sql` file provided in this repository.
   - Execute the script to generate all tables, stored procedures, and initial seed data.

3. **Configure Settings**
   - In the project root, locate `connections.config.example` and `appSettings.config.example`.
   - **Rename** these copies to `connections.config` and `appSettings.config`.
   - In `Web.config` located  in the project root, comment out the codes inside `<system.webServer>` when running the project locally.

4. **Update Credentials**
   - **`connections.config`**: Update `Data Source` to your SQL instance name (e.g., `(localdb)\MSSQLLocalDB`).
   - **`appSettings.config`**: Enter your Gmail App Password (`GooglePass`) for OTP emails and your **PayPal/PayMongo** keys for bookings.

5. **Build & Run**
   - Press `Ctrl+Shift+B` to build the solution.
   - Press `F5` to run the application using **IIS Express**.

## 👥 Contributors
* **Lance Nico D. Dequiña** - dequinalance@gmail.com
* **Erica Therese M. Dominguez** - ericaatherese@gmail.com
* **Alina Mae L. Heissel** - alnm.hssl@gmail.com
