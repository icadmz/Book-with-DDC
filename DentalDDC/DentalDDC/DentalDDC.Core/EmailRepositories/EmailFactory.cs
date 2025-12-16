using DentalDDC.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DentalDDC.Core
{
    public class EmailFactory
    {
        public virtual EmailRepository GetEmailRepository()
        {
            return new EmailRepository();

        }
    }
}