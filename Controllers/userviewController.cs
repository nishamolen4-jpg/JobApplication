using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class userviewController : Controller
    {
        JOBAPPLICATIONEntities db = new JOBAPPLICATIONEntities();
        // GET: userview
        public ActionResult Userview_pageload()
        {

            var USERS = db.USERSLISTAPPLIED(Convert.ToInt32(Session["uid"])).Select(x => new userview
            {
                uname = x.user_name,
                userage = x.user_age,
                uaddress = x.user_address,
                uphone = x.user_ph,
                workstatus = x.workstaus,
                Experience = x.experinceinyear,
                uskill = x.skill,
                qualification = x.qualification,
                email = x.email,
                date = Convert.ToDateTime(x.Enddate),
                photo = x.photo
            }).ToList();
            return View(USERS);
        }
    }
}