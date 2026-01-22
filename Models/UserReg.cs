using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class UserReg
    {
        public int id { get; set; }
        [Required(ErrorMessage = "Enter the name")]
        public string Ename { get; set; }
        [Required(ErrorMessage = "Enter the age")]
        public int Eage { get; set; }

        [Required(ErrorMessage = "Enter the address")]

        public string Eaddress { get; set; }
        [Required(ErrorMessage = "Enter the address")]
        [RegularExpression(@"^[6-9]\d{9}$",
    ErrorMessage = "Enter a valid 10-digit Indian mobile number")]
        public string Phone { get; set; }


        public string skill { get; set; }
        [Required(ErrorMessage = "Enter the skill")]
        public string workstatus { get; set; }
        [Required(ErrorMessage = "Enter the address")]
        public string Experience { get; set; }
        [Required(ErrorMessage = "Enter the address")]
        public string qualification { get; set; }
        
        public string photo { get; set; }
        [EmailAddress(ErrorMessage = "Enter valid email")]
        public string email { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        [Compare("password", ErrorMessage = "password mismatch")]
        public string cpassword { get; set; }
        public string usermsg { get; set; }
    }
}