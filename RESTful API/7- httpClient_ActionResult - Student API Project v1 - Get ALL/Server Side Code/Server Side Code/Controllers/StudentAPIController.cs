using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Server_Side_Code.Models;
using Server_Side_Code.Repositories;

// =====================================================================
// THEORY: ActionResult<T> & HTTP Status Codes
// =====================================================================
// 1. Problem:
//    Returning a raw C# type (e.g., Student or IEnumerable<Student>) only
//    lets you return data — ASP.NET Core automatically sends 200 OK even if
//    you return null. You can't return 404 Not Found or 400 Bad Request.
//
// 2. Core Idea:
//    ActionResult<T> is a generic wrapper that lets an endpoint return EITHER:
//    - A status code response object (OkObjectResult, NotFoundResult, etc.)
//    - The actual typed value (T), which also lets Swagger document the JSON schema.
//
// 3. Under the Hood (Diagram & Purpose):
//
//    IActionResult (Interface)
//      │  Contract for ANY HTTP response object. Defines ExecuteResultAsync(),
//      │  which writes the status code, headers, and body to the response stream.
//      │
//      └── ActionResult (Abstract Base Class implementing IActionResult)
//            │  Parent class for creating status code response objects.
//            │  Holds shared response logic so you don't build responses manually.
//            │
//            ├── OkObjectResult         (200 + body)  <── returned by Ok(value)
//            ├── NotFoundResult         (404)         <── returned by NotFound()
//            ├── BadRequestObjectResult (400 + error) <── returned by BadRequest(msg)
//            └── ObjectResult           (any code)    <── returned by StatusCode(code, value)
//
//    ActionResult<T> (Generic Wrapper Class)
//      ├── Holds a Result (ActionResult)  --> the status code response objects above
//      └── OR a Value (T)                 --> the raw data asked for (defaults to 200 OK)
//      (Uses implicit operators so you can return NotFound() or a raw Student
//       directly from the same method without casting.)
//
// 4. Status Codes:
//    - Helper methods (like Ok(), NotFound(), BadRequest()) are shortcuts that
//      eventually return those status code response objects above.
//    - Common helpers: Ok (200), Created (201), NoContent (204),
//      BadRequest (400), Unauthorized (401), NotFound (404).
//    - For any other code (e.g., 429, 500), use StatusCode(code, value).
//
// 5. Rule of Thumb:
//    - Use ActionResult<T> when the endpoint returns data (e.g., GET, POST).
//    - Use IActionResult when there is no return body (e.g., DELETE -> NoContent).
// =====================================================================

namespace Server_Side_Code.Controllers
{
    [Route("api/Students")] // we hardcode the route as a better practice
    [ApiController]
    public class StudentAPIController : ControllerBase
    {
        // Returning a raw type (IEnumerable<Student>) only works when everything goes right.
        // If something goes wrong and null is returned (type default), ASP.NET Core still sends 200 OK.
        // You cannot return 404 Not Found or 400 Bad Request from this method.
        [HttpGet("GetAllStudents")]
        public IEnumerable<Student> GetAllStudents() => StudentsRepo.StudentsList;

        // ActionResult<T> acts as a wrapper that lets you return EITHER:
        // 1. A status code response object (via helpers like BadRequest, NotFound, Ok)
        // 2. The actual typed data (T) and defaults to 200 OK, which also tells Swagger what JSON shape to document.
        [HttpGet("GetStudentById/{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            if (id < 1) return BadRequest($"Invalid ID: {id}. ID must be 1 or greater.");

            var student = StudentsRepo.StudentsList.FirstOrDefault(x => x.Id == id);

            if (student == null) return NotFound($"Student with ID {id} was not found.");

            return Ok(student);
        }

        // If you need an HTTP status code that doesn't have a built-in helper method
        // (like 429 Too Many Requests, 418, or 500 Internal Server Error), use StatusCode(...).
        [HttpGet("CustomStatusExample")]
        public ActionResult<string> CustomStatusExample()
        {
            // returns an ObjectResult (500 + message)
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong on the server.");
        }
    }
}