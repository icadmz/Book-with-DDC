using AutoMapper;
using DentalDDC.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DentalDDC
{
    public class FactoryObject:Profile
    {
        public static void InitializeFactory()
        {

            DentalDDCFactory.UserFactory = new Core.UserFactory();
            DentalDDCFactory.EmailFactory = new Core.EmailFactory();
        }
    }
}