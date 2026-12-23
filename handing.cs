using system.data.common

#:property PublishAot=false
using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Enter a number to divide 100 by: ");
            string input = Console.ReadLine();
            int divisor = int.Parse(input); // Can throw FormatException or OverflowException
            
            int result = 100 / divisor;     // Can throw DivideByZeroException
            Console.WriteLine($"Result: {result}");

            throw new Exception("Something is broken :(");
           
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Invalid input format: {ex.Message}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        catch (Exception ex) // Catch-all fallback (must come last)
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Message: {ex.Message}");
            // Console.WriteLine($"StackTrace: {ex.StackTrace}");
            // Console.WriteLine($"InnerException: { ex.InnerException }");
            Console.WriteLine("------------------------------------------");

        }
        finally
        {
            // Always executes, whether an exception occurred or not
            Console.WriteLine("Execution attempt finished. Cleaning up resources...");
        }
    }
}


#:property PublishAot=false

namespace Generics
{
    public class Program
    {
        static void Main()
        {
            // Usage
            var intStore = new DataStore<int>();
            intStore.Save(42); // Compile-time type safety!

        }
    }

    // Generic Class Example
    public class DataStore<T> where T: new()
    {
        private T _data;

        public void Save(T item) => _data = item;
        public T Load() => _data;
    }

    public class GenericsTest : DataStore<string>
    {
        public GenericsTest()
        {
            
        }
        
    }
}




#:property PublishAot=false
using System;
using System.Reflection.Metadata.Ecma335;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();
        // Query 1 - Filter -
        // Goal: Find all Computer Science students.
        studentService.FilterData();

    }
}

public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    public List<Student> FilterData()
    {
        var students = GetStudents();
       // var csStudents = students.Where(s => s.Department == "CS");        
       //var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
       //var names = students.Select(s => s.Name);
        // var summaries = students.Select(s => new 
        // { 
        //     FullName = s.Name.ToUpper(), 
        //     IsHonors = s.GPA >= 8.5 
        // }).ToList();
        //return csStudents.ToList();
        // var sortedByDept = students.OrderBy(s => s.Department)
        //                            .ThenByDescending(s => s.GPA);

        return new List<Student>();
    }


}



