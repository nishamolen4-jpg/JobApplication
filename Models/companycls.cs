using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class companycls
    {
        
        [Required(ErrorMessage = "Enter the name")]
        public string Cname { get; set; }
        [EmailAddress(ErrorMessage = "enter valid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Enter the address")]

        public string Caddress { set; get; }

        [RegularExpression(@"^[6-9]\d{9}$",
    ErrorMessage = "Enter a valid 10-digit Indian mobile number")]
        public string Phone { set; get; }
        public string username { set; get; }
        public string password { set; get; }
        [Compare("password", ErrorMessage = "passwordmismatch")]
        public string cpassword { set; get; }
        public string commsg { set; get; }


    }
}