using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Masterdetaile.Models
{
    public class Classes
    {
        [Key]
        public int ClassID { get; set; }
        public string ClassName { get; set; }
        public string Section { get; set; }
    }       
}