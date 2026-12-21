using System.Net.Http.Json;

namespace client_side;


class Program
{
    public static readonly HttpClient httpClient = new HttpClient();
    
    static async Task Main(string[] args)
    {
        httpClient.BaseAddress = new Uri("http://localhost:5212/api/Students/");

        await GetAllStudents();
        
        Console.WriteLine("\nNext Request:\n");
        await GetPassedStudents();
        
        Console.WriteLine("\nNext Request:\n");
        await GetAverageGrades();
        
        Console.WriteLine("\nNext Request:\n");
        await GetStudentByid(2);
    }

    private static async Task GetAllStudents()
    {
        Console.WriteLine("Fetching all students from the server....\n");
        try
        {
            List<Student> students = await httpClient.GetFromJsonAsync<List<Student>>("GetAllStudents");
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
    
    private static async Task GetPassedStudents()
    {
        Console.WriteLine("Fetching passed students..");
        try
        {
            List<Student> passed = await httpClient.GetFromJsonAsync<List<Student>>("GetPassedStudents");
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
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
    
    private static async Task GetAverageGrades()
    {
        Console.WriteLine("Fetching Average Grade..");
        try
        {
            double avg = await httpClient.GetFromJsonAsync<double>("GetAvgGrades");
            Console.WriteLine($"Average Grade is: {avg}");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
    
    private static async Task GetStudentByid(int id)
    {
        Console.WriteLine($"Fetching student with ID{id}..");
        try
        {
            Student student = await httpClient.GetFromJsonAsync<Student>($"GetStudentByid/{id}");
            if (student != null)
            {
                Console.WriteLine($"Student Name: {student.Name}, ID: {student.Id}");
            }
            else
            {
                Console.WriteLine("No passed students");
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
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