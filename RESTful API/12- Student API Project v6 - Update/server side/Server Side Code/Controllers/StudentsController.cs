using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using server_side.Models;
using server_side.Repos;

// HTTP PUT Theory:
// - Purpose: Replaces/updates an existing resource identified by its route ID with the payload in the request body.
// - Return type: ActionResult (non-generic) when returning no body, or ActionResult<T> if returning the updated resource.
// - Common status codes:
//     * 200 OK        -> Updated, returning the updated resource (or a confirmation message).
//     * 204 NoContent -> Updated, returning an empty body (very common in REST APIs).
//     * 400 BadRequest -> Invalid data, failed validation, or route ID doesn't match the body ID.
//     * 404 NotFound  -> Resource with that ID doesn't exist.

namespace Server_Side_code
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        [HttpGet("GetAllStudents")]
        [ProducesResponseType<IEnumerable<Student>>(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(StudentsRepo.StudentsList);
        }

        [HttpGet("GetPassedStudents")]
        [ProducesResponseType<IEnumerable<Student>>(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Student>> GetPassedStudents()
        {
            IEnumerable<Student> passed = StudentsRepo.StudentsList
                .Where(student => student.Grade >= 60);

            return Ok(passed);
        }

        // Added Name = "GetStudentById" (internal alias) so AddNewStudent can
        // reference this route without hardcoding its URL string.
        [HttpGet("GetStudentByID/{id}", Name = "GetStudentById")]
        [ProducesResponseType<Student>(StatusCodes.Status200OK)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult<Student> GetStudentById(int id)
        {
            if (id < 1)
                return BadRequest("ID is not valid.");

            Student? student = StudentsRepo.StudentsList.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return NotFound($"Student with ID {id} was not found.");

            return Ok(student);
        }

        [HttpGet("GetAvgGrade")]
        [ProducesResponseType<double>(StatusCodes.Status200OK)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult<double> GetAverageGrade()
        {
            if (StudentsRepo.StudentsList.Count == 0)
                return NotFound("No Grades Found.");

            double avg = StudentsRepo.StudentsList.Average(student => student.Grade);
            return Ok(avg);
        }

        [HttpPost("AddNewStudent")]
        [ProducesResponseType<Student>(StatusCodes.Status201Created)] // 201, not 200
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        public ActionResult<Student> AddNewStudent(Student newStudent)
        {
            if (newStudent == null || string.IsNullOrWhiteSpace(newStudent.Name) ||
                newStudent.Age < 0 || newStudent.Grade < 0)
            {
                return BadRequest("Invalid Values.");
            }

            // Max + 1 prevents duplicate IDs if items are ever deleted
            newStudent.Id = StudentsRepo.StudentsList.Count > 0
                ? StudentsRepo.StudentsList.Max(s => s.Id) + 1
                : 1;

            StudentsRepo.StudentsList.Add(newStudent);

            // Returns 201 Created + Location header pointing to GetStudentByID/{newId} + JSON body
            return CreatedAtRoute("GetStudentById", new { id = newStudent.Id }, newStudent);
        }

        [HttpDelete("DeleteStudent/{id}")]
        [ProducesResponseType<string>(StatusCodes.Status200OK)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudentById( int id) // since no data sent back, we use ActionResult, we just send the ok object with a message
        {
            if (id < 1) return BadRequest($"ID: {id} is not valid.");
            
            Student? student = StudentsRepo.StudentsList.FirstOrDefault(x => x.Id == id);
            if (student == null) return NotFound($"ID: {id} was not found.");

            StudentsRepo.StudentsList.Remove(student);
            return Ok($"student with ID: {id} was deleted successfully.");
        }

        [HttpPut("UpdateStudent")]
        [ProducesResponseType<Student>(StatusCodes.Status200OK)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult<Student> UpdateStudent(Student newStudentInfo)
        {
            if (newStudentInfo == null || newStudentInfo.Id < 1 || string.IsNullOrWhiteSpace(newStudentInfo.Name) ||
                newStudentInfo.Age < 0 || newStudentInfo.Grade < 0)
            {
                return BadRequest("Invalid Values.");
            }

            Student? studentToUpdate = StudentsRepo.StudentsList.FirstOrDefault(s => s.Id == newStudentInfo.Id);
            if (studentToUpdate == null) return NotFound("Student was not found");

            studentToUpdate.Name = newStudentInfo.Name;
            studentToUpdate.Age = newStudentInfo.Age;
            studentToUpdate.Grade = newStudentInfo.Grade;
            return Ok(studentToUpdate);
        }
    }
}