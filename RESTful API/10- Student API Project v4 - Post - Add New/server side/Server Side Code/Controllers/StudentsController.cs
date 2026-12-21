using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using server_side.Models;
using server_side.Repos;

// =====================================================================
// HTTP POST & CreatedAtRoute - COMPLETE REFERENCE
// =====================================================================
// 1. Problem (Why CreatedAtRoute exists):
//    When a client sends a POST request to create a new resource (like a
//    new student), the server usually generates a new ID and saves it.
//    Returning a plain 200 OK works, but REST conventions expect two
//    things when a resource is created:
//      a) Status code 201 Created (not 200 OK)
//      b) A "Location" HTTP response header containing the exact URL
//         where the client can immediately GET that new resource
//         (e.g., Location: http://localhost:5212/api/Students/GetStudentByID/5)
//
//    Why send the Location header if the client already knows the GET endpoint?
//    You still return the new student (with its Id) in the JSON body, and the
//    Location header is an extra REST standard so the server doesn't force the
//    client to manually build URLs. Think of it like an online order receipt:
//    it gives you the order ID AND a direct link to view it.
//
//    You COULD hardcode that URL string manually, but if the GET route
//    URL ever changes later, your POST method would silently break.
//
// 2. Core Idea (How Route Aliasing + CreatedAtRoute solve it):
//    - Routing clarified: ASP.NET Core's routing middleware is the router
//      (the traffic cop) that reads the incoming URL + HTTP method and
//      forwards the request to your controller method. Your controller is
//      just the destination, not the router.

//    - Instead of hardcoding a URL string, you give your GET endpoint an
//      internal name (think of it as an alias):
//        [HttpGet("GetStudentByID/{id}", Name = "GetStudentById")]
//
//    Then, inside your POST method, you call:
//      return CreatedAtRoute(
//          routeName:   "GetStudentById",            // 1) Which route alias?
//          routeValues: new { id = newStudent.Id },  // 2) Values for its {id} placeholder
//          value:       newStudent                   // 3) JSON object sent in response body
//      );
//
//    Note on the name "CreatedAtRoute": It does NOT mean your method is
//    routing the request. It means "return 201 Created, pointing at the
//    URL generated for this route alias." If you later change the URL from
//    "GetStudentByID/{id}" to "students/{id}", the POST method keeps working
//    without a single change because it relies on the alias, not the URI.
//
//    ASP.NET Core looks up the route by Name, plugs in the new ID, and
//    automatically generates:
//      - HTTP Status: 201 Created
//      - Header:      Location: https://<host>/api/Students/GetStudentByID/<newId>
//      - Body (JSON): { "id": <newId>, "name": "...", ... }
//
// 3. Do you need Name = "..." on [HttpPost]?
//    Usually NO. You only add Name = "..." to routes that you plan to
//    reference from elsewhere in your server code (like a GET route
//    referenced by CreatedAtRoute inside a POST). Clients always call
//    the URL template ("AddNewStudent"), never the internal Name/alias.
//
// 4. [ProducesResponseType] for POST:
//    Because CreatedAtRoute returns 201 (not 200), document it with:
//      [ProducesResponseType<Student>(StatusCodes.Status201Created)]
//      [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
//
// 5. Common Mistake (ID generation in-memory):
//    Using List.Count + 1 works for simple demos, but if you delete a
//    student and then add a new one, two students could end up with the
//    same ID. Using Max(s => s.Id) + 1 avoids duplicate IDs.
// =====================================================================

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
    }
}