using System;
using StudentStatisticsApp;
using Xunit;

namespace StudentStatisticsApp.Tests;

public class StudentStatisticsTests
{
    [Fact]
    public void MedianScore_SortedTenValues_ReturnsAverageOfMiddle()
    {
        var students = CreateStudents(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);

        var median = StudentStatistics.MedianScore(students);

        Assert.Equal(5.5, median, 6);
    }

    [Fact]
    public void MedianScore_UnsortedTenValues_ReturnsAverageOfMiddle()
    {
        var students = CreateStudents(10, 1, 9, 2, 8, 3, 7, 4, 6, 5);

        var median = StudentStatistics.MedianScore(students);

        Assert.Equal(5.5, median, 6);
    }

    [Fact]
    public void ModeScore_SingleMode_ReturnsMode()
    {
        var students = CreateStudents(10, 20, 20, 30, 40, 50, 60, 70, 80, 90);

        var mode = StudentStatistics.ModeScore(students);

        Assert.NotNull(mode);
        Assert.Equal(20, mode!.Value, 6);
    }

    [Fact]
    public void ModeScore_MultipleModes_ReturnsLargestMode()
    {
        var students = CreateStudents(1, 1, 2, 2, 3, 4, 5, 6, 7, 8);

        var mode = StudentStatistics.ModeScore(students);

        Assert.NotNull(mode);
        Assert.Equal(2, mode!.Value, 6);
    }

    [Fact]
    public void ModeScore_NoMode_ReturnsNull()
    {
        var students = CreateStudents(1, 2, 3, 4, 5, 6, 7, 8, 9, 10);

        var mode = StudentStatistics.ModeScore(students);

        Assert.Null(mode);
    }

    [Fact]
    public void SDScore_PopulationStandardDeviation_MatchesExpected()
    {
        var students = CreateStudents(0, 0, 0, 0, 0, 0, 0, 0, 0, 10);

        var sd = StudentStatistics.SDScore(students);

        Assert.Equal(3, sd, 6);
    }

    [Theory]
    [InlineData(70, "B")]
    [InlineData(60, "C")]
    [InlineData(50, "D")]
    [InlineData(40, "F")]
    public void GetGrade_ScoreOnBoundary_FallsToLowerGrade(double score, string expectedGrade)
    {
        const double average = 50;
        const double sd = 10;

        var grade = StudentStatistics.GetGrade(score, average, sd);

        Assert.Equal(expectedGrade, grade);
    }

    private static Student[] CreateStudents(params double[] scores)
    {
        var students = new Student[scores.Length];
        for (var i = 0; i < scores.Length; i++)
        {
            students[i] = new Student(i + 1, $"S{i + 1}", scores[i]);
        }

        return students;
    }
}
