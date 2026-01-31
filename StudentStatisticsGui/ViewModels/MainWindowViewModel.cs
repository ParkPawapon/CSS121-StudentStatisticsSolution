using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using StudentStatisticsApp;
using StudentStatisticsGui.Models;

namespace StudentStatisticsGui.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<StudentRow> Students { get; }
    public string MaxStudentText { get; }
    public string MinStudentText { get; }
    public string AverageText { get; }
    public string ModeText { get; }
    public string MedianText { get; }
    public string StandardDeviationText { get; }
    public string BoundaryPlus2SdText { get; }
    public string BoundaryPlusSdText { get; }
    public string BoundaryAverageText { get; }
    public string BoundaryMinusSdText { get; }

    public MainWindowViewModel()
    {
        var students = BuildSampleStudents();
        var summary = StudentStatistics.Summarize(students);

        Students = new ObservableCollection<StudentRow>(
            students.Select(student =>
            {
                var grade = StudentStatistics.GetGrade(student.Score, summary.Average, summary.StandardDeviation);
                return new StudentRow(student.Id, student.Name, student.Score, grade);
            }));

        MaxStudentText = $"Max student: {FormatStudent(summary.MaxStudent)}";
        MinStudentText = $"Min student: {FormatStudent(summary.MinStudent)}";
        AverageText = $"Average: {summary.Average.ToString("F2", CultureInfo.InvariantCulture)}";
        ModeText = summary.Mode.HasValue
            ? $"Mode: {summary.Mode.Value.ToString("F2", CultureInfo.InvariantCulture)}"
            : "Mode: ไม่มีฐานนิยม";
        MedianText = $"Median: {summary.Median.ToString("F2", CultureInfo.InvariantCulture)}";
        StandardDeviationText = $"SD: {summary.StandardDeviation.ToString("F2", CultureInfo.InvariantCulture)}";

        BoundaryPlus2SdText = $"avg + 2sd = {(summary.Average + (2 * summary.StandardDeviation)).ToString("F2", CultureInfo.InvariantCulture)}";
        BoundaryPlusSdText = $"avg + sd  = {(summary.Average + summary.StandardDeviation).ToString("F2", CultureInfo.InvariantCulture)}";
        BoundaryAverageText = $"avg       = {summary.Average.ToString("F2", CultureInfo.InvariantCulture)}";
        BoundaryMinusSdText = $"avg - sd  = {(summary.Average - summary.StandardDeviation).ToString("F2", CultureInfo.InvariantCulture)}";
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

    private static string FormatStudent(Student student)
    {
        return $"Id {student.Id}, {student.Name}, Score {student.Score.ToString("F2", CultureInfo.InvariantCulture)}";
    }
}
