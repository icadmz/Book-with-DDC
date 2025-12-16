using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Web;

namespace DentalDDC.Library.Security
{
    public class AppState
    {
        public static void LoadState(int userid, string firstname, string lastname, string email, string password, int accessID,
            string referenceid, string paymentstatus, string phonenumber, DateTime birthday)
        {
            var currentState = new CurrentState();
            if (userid != 0)
            {

                currentState.userid = userid;
                currentState.email = email;
                currentState.firstname = firstname;
                currentState.lastname = lastname;
                currentState.password = password;
                currentState.accessID = accessID;
                currentState.referenceid = referenceid;
                currentState.paymentstatus = paymentstatus;
                currentState.birthday = birthday;
                currentState.phonenumber = phonenumber;
            }
            else
            {
                currentState.userid = 0;
                currentState.email = null;
                currentState.firstname = null;
                currentState.lastname = null;
                currentState.password = null;
                currentState.accessID = 0;
                currentState.referenceid = null;
                currentState.paymentstatus = null;
                currentState.paymentstatus = null;
            }

            HttpContext.Current.Session["CurrentState"] = currentState;

        }

        public static CurrentState CurrentState
        {
            get
            {
                return (CurrentState)HttpContext.Current.Session["CurrentState"];
            }
        }




    }
}