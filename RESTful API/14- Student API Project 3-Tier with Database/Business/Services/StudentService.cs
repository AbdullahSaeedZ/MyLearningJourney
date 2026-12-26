namespace Business.Services;
using Business.DTOs;
using Data.Repositories;
using Data.Entities;

public class StudentService
{
    public static List<StudentDTO> GetAllStudents()
    {
        List<Student> students = StudentsRepo.GetAllStudents();
        return students.Select(student => new StudentDTO() { Id = student.Id, Name = student.Name }).ToList();
    }
    
    public static int AddStudent(CreateStudentDTO dto)
    {
        // Map DTO (from API) -> Entity (for Data)
        Student student = new Student
        {
            Name = dto.Name,
            Age = dto.Age,
            Grade = dto.Grade
        };

        return StudentsRepo.AddStudent(student);
    }

    public static bool UpdateStudent(int id, UpdateStudentDTO dto)
    {
        // Map route id + DTO -> Entity (for Data)
        Student student = new Student
        {
            Id = id,
            Name = dto.Name,
            Age = dto.Age,
            Grade = dto.Grade
        };

        return StudentsRepo.UpdateStudent(student);
    }
    
    public static List<StudentDTO> GetPassedStudents()
    {
        List<Student> students = StudentsRepo.GetPassedStudents();
        return students.Select(student => new StudentDTO
        {
            Id = student.Id,
            Name = student.Name,
        }).ToList();
    }

    public static double GetAverageGrades()
    {
        return StudentsRepo.GetAverageGrades();
    }

    public static StudentDTO? GetStudentById(int id)
    {
        Student? student = StudentsRepo.GetStudentById(id);
        if (student == null)
            return null;

        return new StudentDTO
        {
            Id = student.Id,
            Name = student.Name,
        };
    }

    public static bool DeleteStudent(int id)
    {
        return StudentsRepo.DeleteStudent(id);
    }
}