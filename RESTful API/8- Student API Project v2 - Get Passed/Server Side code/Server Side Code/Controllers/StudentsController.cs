using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Server_Side_code.Models;
using Server_Side_Code.Repos;

namespace Server_Side_code
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        [HttpGet("GetAllStudents")]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(StudentsRepo.StudentsList);
        }
        
        [HttpGet("GetPassedStudents")]
        public ActionResult<IEnumerable<Student>> GetPassedStudents()
        {
            IEnumerable<Student> passed = StudentsRepo.StudentsList
                .Where(student => student.Grade >= 60);

            return Ok(passed); // even if 0 found, then query succeeded, and returns empty collection
        }

        [HttpGet("GetAvgGrade")]
        public ActionResult<double> GetAverageGrade()
        {
            // will just clear the list to see the not found object result in swagger and console client
            // notice how it says undocumented below the status code in swagger, will explain in next lesson
            StudentsRepo.StudentsList.Clear();
            if (StudentsRepo.StudentsList.Count == 0) return NotFound("No Grades Found.");
            return Ok(StudentsRepo.StudentsList.Average(student => student.Grade));
        }
    }
}
