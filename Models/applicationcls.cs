using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class applicationcls
    { public int appid { get; set; }
        public int userid { get; set; }
        public int jobid { get; set; }
        public int comid { get; set; }
        public DateTime date { get; set; }
        public string status { get; set; }
        public string resume { get; set; }

    }
}