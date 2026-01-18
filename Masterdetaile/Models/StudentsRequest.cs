using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Masterdetaile.Models
{
    public class StudentsRequest
    {
        public Students Student { get; set; }
        public byte[] ImageFile { get; set; }
        public List<StudentDetailes> StudentDetailes { get; set; }
    }
}