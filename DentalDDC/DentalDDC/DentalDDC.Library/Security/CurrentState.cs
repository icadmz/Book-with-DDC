using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DentalDDC.Library.Security
{
    public class CurrentState
    {
        public int userid { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string password { get; set; }
        public string email { set; get; }

        public int accessID { get; set; }

        public string type { set; get; }

        public string referenceid { set; get; }

        public string paymentstatus { set; get; }

        public DateTime birthday { set; get; }
        public string phonenumber { set; get; }
    }
}