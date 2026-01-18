using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace Masterdetaile.Models
{
    public class School
    {
        [Key]
        public int SchoolID { get; set; }
        public string SchoolName { get; set; }
        public string Address { get; set; }

        public virtual ICollection<Classes> Classes { get; set; } = new List<Classes>();
    }
}