namespace Server_Side_Code.Repos;
using Server_Side_code.Models;

public static class StudentsRepo
{
    // Static list of students, acting as an in-memory data store.
    public static readonly List<Student> StudentsList = new List<Student>
    {
        // Initialize the list with some student objects.
        new Student { Id = 1, Name = "Ali Ahmed", Age = 20, Grade = 88 },
        new Student { Id = 2, Name = "Fadi Khail", Age = 22, Grade = 77 },
        new Student { Id = 3, Name = "Ola Jaber", Age = 21, Grade = 66 },
        new Student { Id = 4, Name = "Alia Maher", Age = 19, Grade = 44 }
    };
}