using DentalDDC.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DentalDDC.Core
{
    public class UserFactory
    {
        public virtual UserRepository GetUserRepository()
        {
            return new UserRepository();

        }
    }
}