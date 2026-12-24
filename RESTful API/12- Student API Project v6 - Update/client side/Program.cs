using System.Net;
using System.Net.Http.Json;

namespace client_side;

class Program
{
    // Reuse a single HttpClient for the whole app to avoid socket exhaustion
    public static readonly HttpClient httpClient = new HttpClient
    {
        BaseAddress = new Uri("http://localhost:5212/api/Students/")
    };

    static async Task Main(string[] args)
    {
        await GetAllStudents();

        Console.WriteLine("\nNext Request:\n");
        await GetPassedStudents();

        Console.WriteLine("\nNext Request:\n");
        await GetAverageGrade();

        Console.WriteLine("\nNext Request:\n");
        await GetStudentById(2);

        Console.WriteLine("\nNext Request:\n");
        await AddNewStudent(new Student(){Name = "Nora", Age = 25, Grade = 93});
        
        Console.WriteLine("\nNext Request:\n");
        await DeleteStudent(5);
        
        Console.WriteLine("\nNext Request:\n");
        await UpdateStudent(new Student(){Id = 1, Name = "Fawaz", Age = 33, Grade = 91});
    }

    private static async Task GetAllStudents()
    {
        Console.WriteLine("Fetching all students from the server....\n");
        try
        {
            // GetFromJsonAsync is a shortcut: it expects 200 OK and parses JSON directly.
            // It throws an exception if the server returns an error (400/404/500).
            List<Student>? students = await httpClient.GetFromJsonAsync<List<Student>>("GetAllStudents");
            if (students != null)
            {
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.Id}, Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
                }
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }

    private static async Task GetPassedStudents()
    {
        Console.WriteLine("Fetching passed students..");
        try
        {
            List<Student>? passed = await httpClient.GetFromJsonAsync<List<Student>>("GetPassedStudents");
            if (passed != null && passed.Count > 0)
            {
                foreach (var s in passed)
                {
                    Console.WriteLine($"Student Name: {s.Name}, Grade: {s.Grade}");
                }
            }
            else
            {
                Console.WriteLine("No passed students");
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }

    private static async Task GetAverageGrade()
    {
        Console.WriteLine("Fetching Average Grade..");
        try
        {
            double avg = await httpClient.GetFromJsonAsync<double>("GetAvgGrade");
            Console.WriteLine($"Average Grade is: {avg}");
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }

    private static async Task GetStudentById(int id)
    {
        Console.WriteLine($"Fetching student with ID {id}..");
        try
        {
            // Using HttpResponseMessage lets us inspect the status code (e.g., 400 or 404)
            // instead of letting GetFromJsonAsync throw an exception immediately.
            using HttpResponseMessage response = await httpClient.GetAsync($"GetStudentByID/{id}");

            if (!response.IsSuccessStatusCode) // True only for 200-299 status codes
            {
                string error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error {(int)response.StatusCode}: {error}");
                return;
            }

            Student? student = await response.Content.ReadFromJsonAsync<Student>();
            if (student != null)
            {
                Console.WriteLine($"Student Name: {student.Name}, ID: {student.Id}");
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }

    private static async Task AddNewStudent(Student newStudent)
    {
        Console.WriteLine("Adding a new student..");
        try
        {
            // Serializes newStudent to JSON and sends an HTTP POST request
            HttpResponseMessage response = await httpClient.PostAsJsonAsync("AddNewStudent", newStudent);

            if (response.StatusCode == HttpStatusCode.Created)
            {
                // Reads the created student object returned by CreatedAtRoute (with its new Id)
                Student created = await response.Content.ReadFromJsonAsync<Student>();
                Console.WriteLine($"Created! ID: {created?.Id}, Name: {created?.Name}");
                Console.WriteLine($"Location Header: {response.Headers.Location}");
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error {(int)response.StatusCode}: {error}");
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }
    
    private static async Task DeleteStudent(int id)
    {
        Console.WriteLine("Deleting student..");
        try
        {
            using HttpResponseMessage response = await httpClient.DeleteAsync($"DeleteStudent/{id}");

            // True for any 2xx status code (e.g., 200 OK or 204 No Content), so it stays working
            // even if the server switches from Ok() to NoContent() later.
            if (response.IsSuccessStatusCode)
            {
                // just for demo, better not to rely on server messages in ui 
                string message = await response.Content.ReadAsStringAsync();
                Console.WriteLine(message);
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error {(int)response.StatusCode}: {error}");
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }
    
    private static async Task UpdateStudent(Student student)
    {
        Console.WriteLine($"Updating student..");
        try
        {
            HttpResponseMessage response = await httpClient.PutAsJsonAsync("UpdateStudent", student);
            
            if (response.IsSuccessStatusCode)
                Console.WriteLine($"Student with ID{student.Id} has been updated successfully.");
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error {(int)response.StatusCode}: {error}");
            }
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Request failed: {e.Message}");
        }
    }
}

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
    public int Grade { get; set; }
}