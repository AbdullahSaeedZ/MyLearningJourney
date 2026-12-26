using System.Data;

namespace Data.Repositories;
using Data.Entities;
using Microsoft.Data.SqlClient;

public class StudentsRepo
{
    static string connectionString =
        "Server=localhost,1433;Database=StudentsDB;User Id=sa;Password=;TrustServerCertificate=True;";
    public static List<Student> GetAllStudents()
    {
        List<Student> list = new List<Student>();

        using SqlConnection connection = new SqlConnection(connectionString);
        string query = "SELECT ID, Name, Age, Grades FROM students";
        using SqlCommand command = new SqlCommand(query, connection);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Student
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Age = reader.GetInt32(reader.GetOrdinal("Age")),
                Grade = reader.GetInt32(reader.GetOrdinal("Grades"))
            });
        }

        return list;
    }

    public static List<Student> GetPassedStudents()
    {
        List<Student> list = new List<Student>();

        using SqlConnection connection = new SqlConnection(connectionString);
        string query = "SELECT ID, Name, Age, Grades FROM students WHERE Grades >= 60";
        using SqlCommand command = new SqlCommand(query, connection);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Student
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Age = reader.GetInt32(reader.GetOrdinal("Age")),
                Grade = reader.GetInt32(reader.GetOrdinal("Grades"))
            });
        }

        return list;
    }

    public static double GetAverageGrades()
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        string query = "SELECT AVG(CAST(Grades AS FLOAT)) FROM students";
        using SqlCommand command = new SqlCommand(query, connection);

        connection.Open();
        object? result = command.ExecuteScalar();

        return result != null && result != DBNull.Value
            ? Convert.ToDouble(result)
            : 0;
    }

    public static Student? GetStudentById(int id)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        string query = "SELECT ID, Name, Age, Grades FROM students WHERE ID = @ID";
        using SqlCommand command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@ID", id);

        connection.Open();
        using SqlDataReader reader = command.ExecuteReader();

        if (reader.Read())
        {
            return new Student
            {
                Id = reader.GetInt32(reader.GetOrdinal("ID")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Age = reader.GetInt32(reader.GetOrdinal("Age")),
                Grade = reader.GetInt32(reader.GetOrdinal("Grades"))
            };
        }

        return null;
    }

    public static int AddStudent(Student student)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        string query = """
            INSERT INTO students (Name, Age, Grades)
            VALUES (@Name, @Age, @Grades);
            SELECT SCOPE_IDENTITY();
            """;
        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@Name", student.Name);
        command.Parameters.AddWithValue("@Age", student.Age);
        command.Parameters.AddWithValue("@Grades", student.Grade);

        connection.Open();
        object? result = command.ExecuteScalar();

        return result != null && result != DBNull.Value
            ? Convert.ToInt32(result)
            : -1;
    }

    public static bool UpdateStudent(Student student)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        string query = """
            UPDATE students
            SET Name = @Name, Age = @Age, Grades = @Grades
            WHERE ID = @ID;
            """;
        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@ID", student.Id);
        command.Parameters.AddWithValue("@Name", student.Name);
        command.Parameters.AddWithValue("@Age", student.Age);
        command.Parameters.AddWithValue("@Grades", student.Grade);

        connection.Open();
        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }

    public static bool DeleteStudent(int id)
    {
        using SqlConnection connection = new SqlConnection(connectionString);
        string query = "DELETE FROM students WHERE ID = @ID;";
        using SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@ID", id);

        connection.Open();
        int rowsAffected = command.ExecuteNonQuery();

        return rowsAffected > 0;
    }
}