using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace Masterdetaile.Models
{
    public class Students
    {
        [Key]
        public int StudentID { get; set; }

        [Required]
        public string StudentName { get; set; }

        public int Roll { get; set; }

        public int Age { get; set; }

        public string StudentImage { get; set; }

        public int ClassID { get; set; }

        // Navigation property for StudentDetailes
        [NotMapped]
        public List<StudentDetailes> StudentDetailes { get; set; }
    }
}