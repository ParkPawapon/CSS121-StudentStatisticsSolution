using System;

namespace StudentStatisticsApp;

public static class Program
{
    public static void Main()
    {
        var students = BuildSampleStudents();
        var summary = StudentStatistics.Summarize(students);

        PrintStudentTable(students, summary.Average, summary.StandardDeviation);
        PrintSummary(summary);
        PrintGradeBoundaries(summary.Average, summary.StandardDeviation);
    }

    private static Student[] BuildSampleStudents()
    {
        return new[]
        {
            new Student(1, "Ann", 95),
            new Student(2, "Ben", 67),
            new Student(3, "Cat", 88),
            new Student(4, "Dan", 74),
            new Student(5, "Eve", 92),
            new Student(6, "Fox", 58),
            new Student(7, "Gus", 81),
            new Student(8, "Hua", 74),
            new Student(9, "Ian", 40),
            new Student(10, "Jia", 67)
        };
    }

    private static void PrintStudentTable(Student[] students, double average, double sd)
    {
        Console.WriteLine("รายชื่อนักศึกษา 10 คน: Id | Name | Score | Grade");
        Console.WriteLine(new string('-', 52));
        foreach (var student in students)
        {
            var grade = StudentStatistics.GetGrade(student.Score, average, sd);
            Console.WriteLine($"{student.Id,2} | {student.Name,-12} | {student.Score,6:F2} | {grade}");
        }
    }

    private static void PrintSummary(StatisticsSummary summary)
    {
        Console.WriteLine();
        Console.WriteLine("สถิติรวม:");
        Console.WriteLine($"Max student: {FormatStudent(summary.MaxStudent)}");
        Console.WriteLine($"Min student: {FormatStudent(summary.MinStudent)}");
        Console.WriteLine($"Average: {summary.Average:F2}");
        Console.WriteLine(summary.Mode.HasValue
            ? $"Mode: {summary.Mode.Value:F2}"
            : "Mode: ไม่มีฐานนิยม");
        Console.WriteLine($"Median: {summary.Median:F2}");
        Console.WriteLine($"SD: {summary.StandardDeviation:F2}");
    }

    private static void PrintGradeBoundaries(double average, double sd)
    {
        Console.WriteLine();
        Console.WriteLine("เส้นแบ่งเกรดที่ใช้:");
        Console.WriteLine($"avg + 2sd = {average + (2 * sd):F2}");
        Console.WriteLine($"avg + sd  = {average + sd:F2}");
        Console.WriteLine($"avg       = {average:F2}");
        Console.WriteLine($"avg - sd  = {average - sd:F2}");
    }

    private static string FormatStudent(Student student)
    {
        return $"Id {student.Id}, {student.Name}, Score {student.Score:F2}";
    }
}
