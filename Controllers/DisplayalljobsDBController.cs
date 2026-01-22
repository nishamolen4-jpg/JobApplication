using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.SqlClient;
using JobApplicationProject.Models;
using System.Data;
using System.Configuration;

namespace JobApplicationProject.Controllers
{
    public class DisplayalljobsDBController : Controller
    {
        JOBAPPLICATIONEntities db = new JOBAPPLICATIONEntities();
        // GET: DisplayalljobsDB
        public ActionResult displayall_pageload(Jobsearch clsobj)
        { 
            Jobsearch jb = new Jobsearch();

            db.expiredjobs();
            jb.selectjob = db.DISPLAY_ALL().Select(x => new Jobsearch.jobList { Job_id = x.Jobid, Company_id = x.Com_id, Job_Tittle = x.Job_title, Job_description = x.description, Job_Skills = x.skill, Job_enddate = Convert.ToDateTime(x.Enddate), Job_Salary = x.salary, Job_Location = x.location, Job_Experience = x.experience }).ToList();
             return View(jb);




        }
        public ActionResult searchjob_click(Jobsearch clsobj)
        {
            string qry = "";
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Job_Experience))
            {
                qry += " and experience like '%" + clsobj.insertse.Job_Experience + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Job_Skills))
            {
                qry += " and skill like '%" + clsobj.insertse.Job_Skills + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Job_Location))
            {
                qry += " and location like '%" + clsobj.insertse.Job_Location + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.Job_Salary))
            {
                qry += " and salary like '%" + clsobj.insertse.Job_Salary + "%'";
            }
            return View("displayall_pageload", getdata(clsobj, qry));
        }

        private Jobsearch getdata(Jobsearch clsobj, string qry)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["importdataconnection"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_Jobserches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var joblist = new Jobsearch();
                while (dr.Read())
                {
                    var jobcls = new Jobsearch.jobList();
                    
                        jobcls.Job_id = Convert.ToInt32(dr["Jobid"].ToString());
                    jobcls.Company_id = Convert.ToInt32(dr["Com_id"].ToString());
                    jobcls.Job_Tittle = dr["Job_title"].ToString();
                    jobcls.Job_description = dr["description"].ToString();
                    

                    jobcls.Job_Experience = dr["experience"].ToString();
                    jobcls.Job_Skills = dr["skill"].ToString();
                    jobcls.Job_Salary = dr["salary"].ToString();
                    jobcls.Job_enddate = Convert.ToDateTime(dr["Enddate"]);
                    jobcls.Job_Location = dr["location"].ToString();
                    jobcls.Job_Status = dr["status"].ToString();

                    joblist.selectjob.Add(jobcls);
                
                }
                con.Close();
                return joblist;

            }
        }
    }
}
