using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class APPLICATIONController : Controller
    {
        JOBAPPLICATIONEntities db = new JOBAPPLICATIONEntities();
        // GET: APPLICATION
        public ActionResult Application_load(int jid,int cid)
        { Session["jid"] = jid;
            Session["cid"] = cid;
            TempData["cid"] = cid;
            ObjectParameter op = new ObjectParameter("status", typeof(int));
            int JOBID = Convert.ToInt32(Session["jid"]);
            int COMID = Convert.ToInt32(Session["cid"]);
            int Userid = Convert.ToInt32(Session["uid"]);
            var getdetails = db.sp_jobprofile1(Convert.ToInt32(Session["jid"])).FirstOrDefault();
            db.CountUserAppliedJob(JOBID,Userid, op);
            int countapply = Convert.ToInt32(op.Value);
            if (countapply==1)
            {
                ViewBag.isapplied = countapply;
            }
          
            return View(getdetails);
        }
        public ActionResult Application_click(HttpPostedFileBase file,applicationcls clsobj )
        {  if(ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/PHS", fname);
                    clsobj.resume= fullpath;
                }
                clsobj.jobid = Convert.ToInt32(Session["jid"]);
                clsobj.comid= Convert.ToInt32(Session["cid"]);
               clsobj.userid = Convert.ToInt32(Session["uid"]);

                clsobj.date= DateTime.Today;
             db.jobapplication_SP1(clsobj.jobid,clsobj.userid,clsobj.comid, clsobj.date,"Apply",clsobj.resume);
                return RedirectToAction("displayall_pageload", "DisplayalljobsDB");
            }
            else
            {
                return View("Application_load", clsobj);
            }
            
        }
    }
}