using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using JobApplicationProject.Models;

namespace JobApplicationProject.Controllers
{
    public class InsertuserDBController : Controller
    {
        JOBAPPLICATIONEntities dbobj = new JOBAPPLICATIONEntities();
        // GET: InsertuserDB
        public ActionResult Insertuser_pageload()
        {
            return View();
        }
        public ActionResult Insertuser_click(UserReg clsobj, HttpPostedFileBase file)
       
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);
                    var s = Server.MapPath("~/PHS");
                    string pa = Path.Combine(s, fname);
                    file.SaveAs(pa);
                    var fullpath = Path.Combine("~/PHS", fname);
                    clsobj.photo = fullpath;
                }
                var getmaxid = dbobj.maxidlogin().FirstOrDefault();
                int mid = Convert.ToInt32(getmaxid);
                int reg_id = 0;
                if(mid==0)
                {
                    reg_id= 1;

                }
                else
                {
                    reg_id = mid + 1;
                }
                dbobj.userreg_sp(reg_id, clsobj.Ename, clsobj.Eage, clsobj.Eaddress,clsobj.Phone,clsobj.skill,clsobj.workstatus,clsobj.Experience,clsobj.qualification, clsobj.photo,clsobj.email);
              dbobj.loginSP(reg_id,clsobj.username, clsobj.password,"USER");
                clsobj.usermsg = "Registered successfully";
                return View("Insertuser_pageload", clsobj);
            }
            return View("Insertuser_pageload", clsobj);
        }
    }
}