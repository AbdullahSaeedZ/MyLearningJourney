using System.Net.Http.Json;

// =====================================================================
// THEORY: HttpClient & URL Resolution
// =====================================================================
// 1. What is HttpClient?
//    HttpClient is C#'s built-in tool for talking to an API server over HTTP.
//    Think of it like a browser inside your code: it sends requests to a URL
//    and brings back the server's response (usually JSON data).
//    - In a console app, create ONE static readonly instance and reuse it
//      (making a new HttpClient for every request can eventually run out of sockets).
//
// 2. How to use it (3 simple steps):
//    a) Set BaseAddress (the main address of the server or controller).
//    b) Call an HTTP method (GET, POST, PUT, DELETE) and pass the endpoint name.
//       Eventually, BaseAddress and the endpoint name are combined together
//       to form the full URI of the endpoint the client will call.
//    c) Convert (deserialize) the JSON response body into a matching C# class.
//
// 3. Common HttpClient Methods (Preview of upcoming lessons):
//    - GET    (GetFromJsonAsync)    -> Read/fetch data (what we are doing right now).
//    - POST   (PostAsJsonAsync)     -> Create/send new data to the server (next lessons).
//    - PUT    (PutAsJsonAsync)      -> Update existing data on the server.
//    - DELETE (DeleteAsync)         -> Remove data from the server.
//
// 4. The URL Resolution Rule (Simple version):
//    When HttpClient combines BaseAddress + endpoint path, think of it like folders:
//    - BaseAddress ends WITH '/'  -> The endpoint name is ADDED to the end.
//      "http://localhost:5212/api/Students/" + "GetAllStudents"
//        => "http://localhost:5212/api/Students/GetAllStudents"
//
//    - BaseAddress has NO '/'     -> The last word gets REPLACED by the endpoint name.
//      "http://localhost:5212/api/Students" + "GetAllStudents"
//        => "http://localhost:5212/api/GetAllStudents"   <-- Drops "Students"!
//
//    - Empty path ""  -> Keeps BaseAddress as-is.
//      Example: "http://localhost:5212/api/Students" + ""
//             => "http://localhost:5212/api/Students"
//
//    - What is the empty path "" for?
//      Some APIs don't have a separate endpoint name for the main action.
//      Instead of GET /api/Students/GetAllStudents, the route is just GET /api/Students.
//      In that case, BaseAddress is ALREADY the full URL, so you pass "" to tell
//      HttpClient: "Don't add anything else—just call BaseAddress exactly as it is."
//
// 5. Targeting the Controller vs. Targeting an Endpoint:
//    - Controller URL (BaseAddress): The group address ("http://localhost:5212/api/Students/").
//      Always end this with '/' so endpoints get appended properly.
//
//    - Endpoint path (in the method): The specific action inside it ("GetAllStudents").
//      Do NOT put a leading '/' here.
// =====================================================================

namespace Client_Side_Code;

class Program
{
    // Reuse a single HttpClient instance to send requests and receive responses.
    // A "client" is code that consumes another service (the API server in this case).
    public static readonly HttpClient httpClient = new HttpClient();

    static async Task Main(string[] args)
    {
        // Targets the controller. Ending with '/' tells HttpClient to append the endpoint
        // name we pass later, forming the complete endpoint URI.
        httpClient.BaseAddress = new Uri("http://localhost:5212/api/Students/");

        await GetAllStudents();
    }

    private static async Task GetAllStudents()
    {
        Console.WriteLine("Fetching all students from the server....\n");
        try
        {
            // This is a GET request (other methods like POST, PUT, DELETE come in later lessons).
            // "GetAllStudents" is combined with BaseAddress to call:
            //   http://localhost:5212/api/Students/GetAllStudents
            // Then it reads the JSON response body and maps it into IEnumerable<Student>.
            var students = await httpClient.GetFromJsonAsync<IEnumerable<Student>>("GetAllStudents");

            if (students != null)
            {
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

// Local model matching the JSON shape documented by the server's API (Swagger),
// thats how we know how to map json content in our app, by reading the api docs.
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int Grade { get; set; }
}