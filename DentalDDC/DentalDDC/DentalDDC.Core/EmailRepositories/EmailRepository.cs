using DentalDDC.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace DentalDDC.Repositories
{
    public class EmailRepository
    {
        DentalDDCDataContext conn = new DentalDDCDataContext(ConfigurationManager.ConnectionStrings["SQL_DENTALConnectionString"].ConnectionString);


        //public string GetEmailSignUpBody (string to, string OTPCode)
        //{
        //    return conn.usp_Email_GetSignUpBody(to, OTPCode).ToString();

        //}



     
    }
}