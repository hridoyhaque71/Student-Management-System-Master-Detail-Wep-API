using Masterdetaile.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace Masterdetaile.Controllers
{
    public class SchoolController : ApiController
    {
        AppDbContext db = new AppDbContext();

        [HttpGet]
        public IHttpActionResult GetStudents()
        {
            var students = (from s in db.Students select s).ToList();
            return Json(students);
        }

        [HttpPost]
        public IHttpActionResult PostStudents(StudentsRequest request)
        {
            if (request.Student == null)
            {
                return BadRequest("Student data is null.");
            }

            Students ostudent = request.Student;
            byte[] imageFile = request.ImageFile;

            // Save image
            if (imageFile != null && imageFile.Length > 0)
            {
                string fileName = Guid.NewGuid().ToString() + ".jpg";
                string filePath = Path.Combine("~/Images/", fileName);
                File.WriteAllBytes(HttpContext.Current.Server.MapPath(filePath), imageFile);
                ostudent.StudentImage = filePath;
            }

            // Create new student object
            Students student = new Students
            {
                StudentName = ostudent.StudentName,
                Roll = ostudent.Roll,
                Age = ostudent.Age,
                StudentImage = ostudent.StudentImage,
                ClassID = ostudent.ClassID
            };

            db.Students.Add(student);
            db.SaveChanges();

            // Add StudentDetailes
            if (request.StudentDetailes != null)
            {
                foreach (var detail in request.StudentDetailes)
                {
                    StudentDetailes studentDetail = new StudentDetailes
                    {
                        StudentId = student.StudentID,
                        SchoolId = detail.SchoolId,
                        ClassId = detail.ClassId
                    };
                    db.StudentDetailes.Add(studentDetail);
                }
                db.SaveChanges();
            }

            return Ok("Student added successfully.");
        }
    }
}