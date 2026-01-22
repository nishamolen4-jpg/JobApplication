using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class loginDBController : Controller
    {
        JOBAPPLICATIONEntities dbobj = new JOBAPPLICATIONEntities();
        // GET: loginDB
        public ActionResult Insertlogin_pageload()
        {
            return View();
        }
        public ActionResult UserHome()
        {
            return View();
        }
        public ActionResult companyHome()
        {
            return View();
        }
        public ActionResult Insertlogin_click(logincls clsobj)
        {
            if (ModelState.IsValid)
            {
                var val = dbobj.count_id(clsobj.UNAME, clsobj.PASSWORD).First();
                if (val == 1)
                {
                    var UID = dbobj.login_id(clsobj.UNAME, clsobj.PASSWORD).FirstOrDefault();
                    Session["uid"] = UID;
                    var logintype = dbobj.USER_TYPE(clsobj.UNAME, clsobj.PASSWORD).FirstOrDefault();
                    if (logintype == "USER")
                    {
                        return RedirectToAction("UserHome");
                    }
                    else if (logintype == "COMPANY")
                    {
                        return RedirectToAction("companyHome");
                    }

                }

            }
            return RedirectToAction("Insertlogin_pageload");

        }
    }
}