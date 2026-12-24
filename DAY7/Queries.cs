
using System;
using System.Collections.Generic;
using System.Linq;

// Query 13 - Grouping Result DTO
public record StudentGroupingData(
    string Department,
    int StudentCount,
    double AverageGPA
);

// Query 14 - Inner Join Result DTO
public record StudentCourse(
    string StudentName,
    string CourseName
);

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1 - Filter
        Console.WriteLine("\n===== Query 1 - Filter =====");

        var csStudents = studentService.FilterData();

        foreach (var s in csStudents)
        {
            Console.WriteLine($"{s.Name} | {s.Department} | GPA: {s.GPA}");
        }

        // Query 7 - Pagination
        Console.WriteLine("\n===== Query 7 - Pagination =====");

        var paginatedStudents = studentService.Pagination();

        foreach (var s in paginatedStudents)
        {
            Console.WriteLine($"{s.Name} | GPA: {s.GPA}");
        }

        // Query 8 - FirstOrDefault
        Console.WriteLine("\n===== Query 8 - FirstOrDefault =====");

        var student = studentService.SafeSingleTimeRetrival();

        if (student != null)
        {
            Console.WriteLine($"Name: {student.Name}");
            Console.WriteLine($"Department: {student.Department}");
        }
        else
        {
            Console.WriteLine("No CIVIL student found.");
        }

        // Query 9 - SingleOrDefault
        Console.WriteLine("\n===== Query 9 - SingleOrDefault =====");

        var uniqueStudent = studentService.UniqueIdLookUp();

        if (uniqueStudent != null)
        {
            Console.WriteLine($"ID: {uniqueStudent.Id}");
            Console.WriteLine($"Name: {uniqueStudent.Name}");
            Console.WriteLine($"Department: {uniqueStudent.Department}");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }

        // Query 10 - Any and All
        Console.WriteLine("\n===== Query 10 - Any and All =====");

        var result = studentService.CheckingConditions();

        Console.WriteLine($"Any student has GPA below 7: {result.hasLowGpa}");
        Console.WriteLine($"Are all students adults: {result.isAllAreAdults}");

        // Query 11 - Basic Aggregations
        Console.WriteLine("\n===== Query 11 - Basic Aggregations =====");

        var aggregation = studentService.BasicAggrigations();

        Console.WriteLine($"Total CS Students: {aggregation.totalCsStudents}");
        Console.WriteLine($"Average GPA: {aggregation.averageGpa:F2}");
        Console.WriteLine($"Highest GPA: {aggregation.highestGpa}");
        Console.WriteLine($"Lowest GPA: {aggregation.lowestGpa}");

        // Query 12 - Remove Duplicates
        Console.WriteLine("\n===== Query 12 - Remove Duplicates =====");

        var departments = studentService.RemoveDuplicates();

        foreach (var department in departments)
        {
            Console.WriteLine(department);
        }

        // Query 13 - GroupBy
        Console.WriteLine("\n===== Query 13 - Grouping Data =====");

        var groupingData = studentService.GroupingData();

        foreach (var group in groupingData)
        {
            Console.WriteLine(
                $"Department: {group.Department} | " +
                $"Student Count: {group.StudentCount} | " +
                $"Average GPA: {group.AverageGPA:F2}");
        }

        // Query 14 - Inner Join
        Console.WriteLine("\n===== Query 14 - Inner Join =====");

        var joinedData = studentService.InnerJoin();

        foreach (var item in joinedData)
        {
            Console.WriteLine(
                $"Student: {item.StudentName} | Course: {item.CourseName}");
        }

        // Query 15 - SelectMany
        Console.WriteLine("\n===== Query 15 - SelectMany =====");

        var skills = studentService.FlattingNestedCollections();

        foreach (var skill in skills)
        {
            Console.WriteLine(skill);
        }

        Console.WriteLine("\n===== All Queries Completed Successfully =====");
    }
}

public class StudentService
{
    // Student DTO
    public record Student(
        int Id,
        string Name,
        string Department,
        int Age,
        double GPA
    );

    // Course Enrollment DTO
    public record CourseEnrollment(
        int StudentId,
        string CourseName
    );

    // Get all students
    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav", "CS", 20, 8.9),
            new(2, "Priya", "CS", 21, 9.4),
            new(3, "Rohan", "ECE", 22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS", 23, 6.5),
            new(6, "Neha", "ECE", 21, 8.9),
            new(7, "Kabir", "MECH", 22, 7.8)
        ];
    }

    // Get course enrollments
    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return
        [
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        ];
    }

    // Query 1 - Filter
    public List<Student> FilterData()
    {
        var students = GetStudents();

        return students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    // Query 7 - Pagination
    public List<Student> Pagination()
    {
        var students = GetStudents();

        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }

    // Query 8 - FirstOrDefault
    public Student? SafeSingleTimeRetrival()
    {
        var students = GetStudents();

        return students.FirstOrDefault(
            s => s.Department == "CIVIL");
    }

    // Query 9 - SingleOrDefault
    public Student? UniqueIdLookUp()
    {
        var students = GetStudents();

        return students.SingleOrDefault(s => s.Id == 2);
    }

    // Query 10 - Any and All
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        var students = GetStudents();

        bool hasLowGpa = students.Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }

    // Query 11 - Basic Aggregations
    public (
        int totalCsStudents,
        double averageGpa,
        double highestGpa,
        double lowestGpa
    ) BasicAggrigations()
    {
        var students = GetStudents();

        int csCount = students.Count(s => s.Department == "CS");

        double avgGpa = students.Average(s => s.GPA);

        double highestGpa = students.Max(s => s.GPA);

        double lowestGpa = students.Min(s => s.GPA);

        return (csCount, avgGpa, highestGpa, lowestGpa);
    }

    // Query 12 - Distinct
    public List<string> RemoveDuplicates()
    {
        var students = GetStudents();

        return students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }

    // Query 13 - GroupBy
    public List<StudentGroupingData> GroupingData()
    {
        var students = GetStudents();

        return students
            .GroupBy(s => s.Department)
            .Select(group => new StudentGroupingData(
                group.Key,
                group.Count(),
                Math.Round(group.Average(s => s.GPA), 2)
            ))
            .ToList();
    }

    // Query 14 - Inner Join
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        return students.Join(
            enrollments,
            student => student.Id,
            enrollment => enrollment.StudentId,
            (student, enrollment) =>
                new StudentCourse(
                    student.Name,
                    enrollment.CourseName
                )
        ).ToList();
    }

    // Query 15 - SelectMany
    public List<string> FlattingNestedCollections()
    {
        var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new List<string> { "C#", "SQL" }),
            ("Priya", new List<string> { "Python", "C#", "Docker" })
        };

        return studentSkills
            .SelectMany(s => s.Skills)
            .Distinct()
            .ToList();
    }
}
