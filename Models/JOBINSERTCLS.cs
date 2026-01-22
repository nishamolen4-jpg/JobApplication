using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace JobApplicationProject.Models
{
    public class JOBINSERTCLS
    {
        public int com_id { get; set; }

        [Required(ErrorMessage = "Enter the Job title")]
        public string Jname { get; set; }
       
        [Required(ErrorMessage = "Enter the Job experience")]
        public string Jexp { get; set; }
    
        [Required(ErrorMessage = "Enter the Job skill")]
        public string Jskill { get; set; }
        
        [Required(ErrorMessage = "Enter the Job location")]
        public string Jloc { get; set; }
       
        [Required(ErrorMessage = "Enter the Job details")]
        public string Jdesc { get; set; }
       
        [Required(ErrorMessage = "Enter the Job date")]
        public DateTime Jdate { get; set; }
     
        [Required(ErrorMessage = "Enter the expected salary")]
        public string Jsal { get; set; }
        public string JMSG { get; set; }
     









    }
}