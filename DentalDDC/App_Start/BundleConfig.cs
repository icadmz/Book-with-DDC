using System.Web;
using System.Web.Optimization;

namespace DentalDDC
{
    public class BundleConfig
    {
        // For more information on bundling, visit https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at https://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                    "~/Scripts/bootstrap.js"));

            bundles.Add(new ScriptBundle("~/bundles/Datatables").Include(
        "~/Scripts/datatables/datatables/js/datatables.min.js",
        //"~/Scripts/datatables/datatables/js/datatables.js",
        //"~/Scripts/datatables/datatables/js/dataTables.scrollResize.js",
        "~/Scripts/datatables/datatables/js/jquery.dataTables.js",
        "~/Scripts/datatables/datatables/js/jquery.dataTables.min.js",
        "~/Scripts/datatables/datatables/js/dataTables.fixedColumns.js",
        "~/Scripts/datatables/datatables/js/fixedColumns.dataTables.js",
         "~/Scripts/datatables/Buttons/js/dataTables.buttons.min.js",
        "~/Scripts/datatables/Buttons/js/buttons.colVis.min.js",
        "~/Scripts/datatables/Buttons/js/buttons.flash.min.js",
        "~/Scripts/datatables/Buttons/js/buttons.html5.min.js",
        "~/Scripts/datatables/Buttons/js/buttons.print.min.js",
         "~/Scripts/datatables/jszip/jszip.min.js"


));

            //bundles.Add(new StyleBundle("~/Content/css").Include(
            bundles.Add(new StyleBundle("~/bundles/sitecss").Include(
                "~/Content/CSS/datatable.min.css",
                 "~/Scripts/datatables/datatables/css/datatables.datatables.css",
                 //"~/Content/CSS/bootstrap-icons/font/bootstrap-icons.css",
                 "~/Content/CSS/loader.css",
                 "~/Content/CSS/AdminSideBar.css"
                          , "~/Content/CSS/AdminDashboard.css"
                          , "~/Content/CSS/PatientDashboard.css"
                          , "~/Content/CSS/Appointments.css"
                          , "~/Content/CSS/Services.css"
                          , "~/Content/CSS/Patients.css"
                          , "~/Content/CSS/Administrators.css"
                          , "~/Content/CSS/Payments.css"
                          , "~/Content/CSS/Reports.css"
                          , "~/Content/CSS/Booking.css",
                       "~/Content/CSS/ForgotPassword.css",
                       "~/Content/CSS/Login.css",
                       "~/Content/CSS/Signup.css",
                       "~/Content/CSS/Terms.css",
                      "~/Content/CSS/OtpCerification.css",
                        "~/Content/CSS/App.css",
                         "~/Content/bootstrap.css"   
             ).Include("~/Content/CSS/bootstrap-icons/font/bootstrap-icons.css", new CssRewriteUrlTransform()));

            BundleTable.EnableOptimizations = false;
        }
    }
}
