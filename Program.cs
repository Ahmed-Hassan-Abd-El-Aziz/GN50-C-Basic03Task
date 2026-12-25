namespace StudentReportTask;

/// <summary>
/// Session task: read a student's name, age and three grades, then print a formatted report
/// with the total, the average, pass/fail and the age category.
/// </summary>
public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Student Information");
        Console.WriteLine("-------------------");

        Console.Write("Student Name: ");
        string name = Console.ReadLine() ?? string.Empty;

        int age = ReadInt("Age: ");
        int grade1 = ReadInt("Grade 1: ");
        int grade2 = ReadInt("Grade 2: ");
        int grade3 = ReadInt("Grade 3: ");

        int total = grade1 + grade2 + grade3;
        double average = total / 3.0;
        string status = average >= 50 ? "Passed" : "Failed";
        string ageCategory = age >= 18 ? "Adult" : "Minor";

        Console.WriteLine();
        Console.WriteLine("========== REPORT ==========");
        Console.WriteLine($"Name          : {name}");
        Console.WriteLine($"Age           : {age} ({ageCategory})");
        Console.WriteLine($"Grade 1       : {grade1}");
        Console.WriteLine($"Grade 2       : {grade2}");
        Console.WriteLine($"Grade 3       : {grade3}");
        Console.WriteLine($"Total Grades  : {total}");
        Console.WriteLine($"Average Grade : {average:F2}");
        Console.WriteLine($"Status        : {status}");
        Console.WriteLine("============================");
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value))
                return value;
            Console.WriteLine("Invalid number, try again.");
        }
    }
}
