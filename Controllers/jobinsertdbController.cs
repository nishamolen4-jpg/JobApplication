using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class jobinsertdbController : Controller
    {
        JOBAPPLICATIONEntities dbobj = new JOBAPPLICATIONEntities();
        // GET: jobinsertdb
        public ActionResult Insertjob_pageload()
        { 
            return View();
        }
        public ActionResult Insertjob_click(JOBINSERTCLS clsobj)
        { if(ModelState.IsValid)
            {
               // clsobj.Jdate = DateTime.Now.ToString("dd/MM/yyyy");
                clsobj.com_id = Convert.ToInt32(Session["uid"]);
                var job = dbobj.JOB_INSERT_sp1(clsobj.com_id, clsobj.Jname, clsobj.Jexp, clsobj.Jskill, clsobj.Jloc, clsobj.Jdesc, "AVAILABLE", clsobj.Jsal,clsobj.Jdate);
                clsobj.JMSG = "JOB REGISTERED SUCCESSFULLY";
                return View("Insertjob_pageload", clsobj);
            }
            return View("Insertjob_pageload", clsobj);






        }
    }
}