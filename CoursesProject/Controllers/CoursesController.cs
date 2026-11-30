using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CoursesProject.Models;
using System.Collections.Generic;

namespace CoursesProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {

        [HttpGet]
        public IEnumerable<Course> GetCourses()
        {
            var courses = new List<Course>()
            {
                new Course  (1, "CSharp", "CSharp cource" ),
                new Course (2, "English", "English cource" ),
                new Course (3, "Math", "Math cource" )
            };

           

            return courses;
           
        }

    }
}
