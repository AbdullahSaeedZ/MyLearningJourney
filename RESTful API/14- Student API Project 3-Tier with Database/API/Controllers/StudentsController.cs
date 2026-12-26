using Business.DTOs;
using Business.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _14__Student_API_Project_3_Tier_with_Database.Controllers
{
    // Base URI: lowercase, plural noun representing the resource (not a verb)
    [Route("api/students")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        // GET /api/students -> The HTTP method carries the verb, so no "GetAllStudents" in the URI
        [HttpGet]
        [ProducesResponseType<IEnumerable<StudentDTO>>(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<StudentDTO>> GetAllStudents() => Ok(StudentService.GetAllStudents());
        
        // GET /api/students/passed -> Drops "Get"; keeps only the lowercase filter name
        [HttpGet("passed")]
        [ProducesResponseType<IEnumerable<StudentDTO>>(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<StudentDTO>> GetPassedStudents() => Ok(StudentService.GetPassedStudents());
        
        // GET /api/students/average-grade -> Lowercase kebab-case for multi-word routes
        [HttpGet("average-grade")]
        [ProducesResponseType<double>(StatusCodes.Status200OK)]
        public ActionResult<double> GetAverageGrades() => Ok(StudentService.GetAverageGrades());

        // GET /api/students/{id} -> Named so CreatedAtRoute in POST can build the Location header
        [HttpGet("{id}", Name = "GetStudentById")]
        [ProducesResponseType<StudentDTO>(StatusCodes.Status200OK)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult<StudentDTO> GetStudentById(int id)
        {
            if (id < 1) return BadRequest("ID is not valid");
            StudentDTO? student = StudentService.GetStudentById(id);
            if (student is null) return NotFound($"No such Student with ID{id}");
            return Ok(student);
        }
        
        // PUT /api/students -> Prefer [HttpPut("{id}")] so the target ID is in the URI like GET/DELETE
        [HttpPut("{id}")]
        // 204 No Content has no body, so drop <string> from ProducesResponseType
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult UpdateStudent(int id, UpdateStudentDTO student)
        {
            if (student == null || id < 1 || string.IsNullOrWhiteSpace(student.Name) || student.Grade < 0 || student.Age < 0) 
                return BadRequest("Info is not valid");

            // 204 No Content: update succeeded and there is no new data to send back
            if (StudentService.UpdateStudent(id, student))
                return NoContent();
            
            return NotFound($"Student with ID {id} was not found");
        }
        
        // DELETE /api/students/{id} -> Shares the same URI as GET/PUT {id}; HTTP method distinguishes the action
        [HttpDelete("{id}")]
        // 204 No Content has no body, so drop <string> from ProducesResponseType
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
        public ActionResult DeleteStudent(int id)
        {
            if (id < 1) return BadRequest("ID is not valid");
            
            // 204 No Content: student was deleted and there is nothing to return
            if (StudentService.DeleteStudent(id))
                return NoContent();
            
            return NotFound($"Student with ID {id} was not found");
        }

        // POST /api/students -> Creates a new student; no "AddStudent" verb in the URI
        [HttpPost]
        // Match the actual return type: StudentDTO (not int)
        [ProducesResponseType<StudentDTO>(StatusCodes.Status201Created)]
        [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)] 
        public ActionResult<StudentDTO> AddStudent(CreateStudentDTO student)
        {
            // CreateStudentDTO excludes Id so clients can't send one on creation
            if (student == null || string.IsNullOrWhiteSpace(student.Name) || student.Grade < 0 || student.Age < 0) 
                return BadRequest("Info is not valid");

            int newId = StudentService.AddStudent(student);
            
            // 500 Problem Details when the insert fails on the server/database side
            if (newId <= 0)
                return Problem(
                    detail: "Failed to create student.",
                    statusCode: StatusCodes.Status500InternalServerError);
            
            // Return StudentDTO so the newly generated Id is included in the JSON body
            StudentDTO createdStudent = new StudentDTO
            {
                Id = newId,
                Name = student.Name,
            };

            // 201 Created: route value 'id' must match {id} in GetStudentById to populate the Location header
            return CreatedAtRoute("GetStudentById", new { id = newId }, createdStudent);
        }
        
        
        // Note: This lacks validations and security checks and more.
       // Concept: since we basically deal with bytes sent over network everytime,
       // this allows us to send any type of data, but here we need to differentiate its type to deal with images
       // so ASP.NET Core binds those bytes to IFormFile, and we unwrap it to a Stream at the controller boundary
       // so the Business layer stays HTTP-agnostic. This exact same flow works for any file type
       // (PDF, Word doc, video, etc.)—only the allowed extensions, size limits, and storage rules change.
       [HttpPost("upload-image")]
       [ProducesResponseType<string>(StatusCodes.Status200OK)]
       [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
       [ProducesResponseType(StatusCodes.Status500InternalServerError)]
       public async Task<ActionResult<string>> UploadImage(IFormFile file)
       {
           if (file == null || file.Length == 0)
               return BadRequest("No file uploaded.");

           try
           {
               await using Stream stream = file.OpenReadStream();
               string savedFileName = await FileService.SaveImageAsync(stream, file.FileName, file.Length);
               return Ok(savedFileName);
           }
           catch (ArgumentException ex)
           {
               return BadRequest(ex.Message);
           }
       }

       // Note: This lacks validations and security checks and more.
       // Concept: since we basically deal with bytes sent over network everytime,
       // downloading files over HTTP simply streams raw bytes back to the client.
       // The MIME type (Content-Type header) tells the client how to interpret those bytes
       // (e.g., image/png, application/pdf, or Word MIME type). Because it is just bytes + a header,
       // this same pattern serves any file type from disk, cloud storage, or a database.
       // mime handling is inside the file service in business layer
       [HttpGet("image/{fileName}")]
       [ProducesResponseType(StatusCodes.Status200OK)]
       [ProducesResponseType<string>(StatusCodes.Status400BadRequest)]
       [ProducesResponseType<string>(StatusCodes.Status404NotFound)]
       public IActionResult GetImage(string fileName)
       {
           try
           {
               var (imageStream, mimeType) = FileService.LoadImage(fileName);
               return File(imageStream, mimeType); // File() disposes the stream after sending the response
           }
           catch (ArgumentException ex)
           {
               return BadRequest(ex.Message);
           }
           catch (FileNotFoundException ex)
           {
               return NotFound(ex.Message);
           }
       }
    }
}