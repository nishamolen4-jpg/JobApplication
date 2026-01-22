using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class companyDBController : Controller
    { JOBAPPLICATIONEntities dbobj = new JOBAPPLICATIONEntities();
        // GET: companyDB
        public ActionResult Insertcompany_pageload()
        {
            return View();
        }
        public ActionResult Insertcompany_click(companycls clobj)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = dbobj.maxidlogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (mid == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = mid + 1;
                }
                dbobj.company_sp(regid, clobj.Cname,clobj.Email, clobj.Caddress, clobj.Phone);
                dbobj.loginSP(regid,clobj.username, clobj.password,"COMPANY");
                clobj.commsg = "success";
                return View("Insertcompany_pageload", clobj);

            }
            return View("Insertcompany_pageload", clobj);
        }
    }
}