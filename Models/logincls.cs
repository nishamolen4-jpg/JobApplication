using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class logincls
    { [Required(ErrorMessage = "enter valid username")]
        public string UNAME { get; set; }
        [Required(ErrorMessage = "enter valid password")]
        public string PASSWORD { get; set; }
        public string MSG { get; set; }
        public string LTYPE { get; set; }
    }
}