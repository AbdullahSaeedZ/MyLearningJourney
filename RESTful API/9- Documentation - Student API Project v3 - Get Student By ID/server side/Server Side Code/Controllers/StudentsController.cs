using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using server_side.Models;
using server_side.Repos;

// =====================================================================
// API DOCUMENTATION IN ASP.NET CORE (COMPLETE REFERENCE)
// =====================================================================
// 1. What is API Documentation & Where Do We See It?
//    API documentation is a contract describing every endpoint your server
//    exposes: its URL, HTTP method, parameters, possible status codes, and
//    the JSON shape of each response.
//    - In ASP.NET Core, this metadata is generated in the OpenAPI (JSON)
//      format and viewed in a browser UI like Swagger UI (e.g., /swagger).
//    - Frontend/client developers rely on it so they don't have to read your
//      server's source code to know how to call your API.
//
// 2. How Documentation is Implemented in Code:
//    By default, ASP.NET Core can only infer the success type (T) from
//    ActionResult<T>. It does not automatically know every error status code
//    (like 400 or 404) that your if-statements might return.
//    You tell OpenAPI/Swagger about those responses using one of two ways:
//      A) Attributes: [ProducesResponseType<T>(statusCode)] (Controllers)
//      B) Typed return signatures: Results<T1, T2, ...>     (Minimal APIs)
//
// 3. Controllers vs. Minimal APIs (Which Approach Belongs Where?):
//    - Controllers (class inheriting ControllerBase):
//        Standard: ActionResult<T> + [ProducesResponseType<T>(code)]
//        Why: Keeps full MVC features (content negotiation, action filters).
//    - Minimal APIs (app.MapGet(...) lambdas in Program.cs):
//        Standard: TypedResults + Results<T1, T2, ...>
//        Why: Built specifically for Minimal APIs; gives compile-time safety
//             because every possible response type is in the signature.

//    - Using TypedResults/Results<...> inside Controllers? :
//        Technically allowed in ASP.NET Core 7+, since controllers can execute
//        IResult objects, BUT it bypasses MVC features like content negotiation
//        and action filters that expect ActionResult. Use sparingly.
//
// 4. Why Attributes Get Messy in Bigger Codebases:
//    - Attributes are just metadata; the C# compiler alone does NOT verify
//      that they match your actual return statements.
//    - If a developer adds `return Conflict();` and forgets to add
//      `[ProducesResponseType(StatusCodes.Status409Conflict)]`, the code
//      still compiles, and Swagger documentation silently goes out of sync.

//    - Fix for Controllers: Add the line below to your .csproj file so the
//      IDE/compiler warns you whenever returns and attributes don't match:
//        <IncludeOpenAPIAnalyzers>true</IncludeOpenAPIAnalyzers>
// =====================================================================

namespace Server_Side_code
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // -----------------------------------------------------------------
        // EXAMPLE 1: Raw ActionResult<T> (No [ProducesResponseType])
        // Swagger knows 200 OK returns IEnumerable<Student>, which is fine
        // only when an endpoint never returns 400/404/etc.
        // -----------------------------------------------------------------
        [HttpGet("GetAllStudents")]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(StudentsRepo.StudentsList);
        }

        // -----------------------------------------------------------------
        // EXAMPLE 2: Non-generic [ProducesResponseType(statusCode)]
        // Tells Swagger which status codes are possible (400, 404, 200),
        // but does NOT describe the body type for 400/404.
        // -----------------------------------------------------------------
        [HttpGet("GetPassedStudents")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Student>> GetPassedStudents()
        {
            IEnumerable<Student> passed = StudentsRepo.StudentsList
                .Where(student => student.Grade >= 60);

            return Ok(passed);
        }

        // -----------------------------------------------------------------
        // EXAMPLE 3: Generic [ProducesResponseType<T>(statusCode)] (Standard for Controllers)
        // Cleaner .NET 8+ syntax that documents BOTH the status code AND the
        // exact response body type in Swagger.
        // Pair with <IncludeOpenAPIAnalyzers>true</IncludeOpenAPIAnalyzers>
        // in the .csproj to catch mismatches at compile time.
        // -----------------------------------------------------------------
        [HttpGet("GetStudentByID/{id}")]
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

        // -----------------------------------------------------------------
        // EXAMPLE 4: Results<...> + TypedResults inside a Controller
        // Works in ASP.NET Core 7+ and enforces compile-time checking without
        // attributes, BUT bypasses some MVC features (like content negotiation).
        // Mainly recommended for Minimal APIs (shown below).
        // -----------------------------------------------------------------
        [HttpGet("GetAvgGrade")]
        public Results<Ok<double>, NotFound<string>> GetAverageGrade()
        {
            if (StudentsRepo.StudentsList.Count == 0)
                return TypedResults.NotFound("No Grades Found.");

            double avg = StudentsRepo.StudentsList.Average(student => student.Grade);
            return TypedResults.Ok(avg);
        }
    }
}

/*
// ---------------------------------------------------------------------
// EXAMPLE 5: Minimal API equivalent (placed in Program.cs, not a Controller)
// TypedResults + Results<...> is the standard here: no attributes needed,
// full Swagger docs automatically, and compile-time safety.
// ---------------------------------------------------------------------
app.MapGet("/api/Students/Minimal/{id}", Results<Ok<Student>, BadRequest<string>, NotFound<string>> (int id) =>
{
    if (id < 1)
        return TypedResults.BadRequest("ID is not valid.");

    var student = StudentsRepo.StudentsList.FirstOrDefault(s => s.Id == id);
    if (student == null)
        return TypedResults.NotFound($"Student with ID {id} was not found.");

    return TypedResults.Ok(student);
});
*/