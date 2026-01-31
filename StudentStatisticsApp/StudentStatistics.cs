using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentStatisticsApp;

public static class StudentStatistics
{
    public static Student MaxStudent(Student[] students)
    {
        EnsureNotEmpty(students);

        var max = students[0];
        for (var i = 1; i < students.Length; i++)
        {
            var current = students[i];
            if (current.Score > max.Score || (current.Score == max.Score && current.Id < max.Id))
            {
                max = current;
            }
        }

        return max;
    }

    public static Student MinStudent(Student[] students)
    {
        EnsureNotEmpty(students);

        var min = students[0];
        for (var i = 1; i < students.Length; i++)
        {
            var current = students[i];
            if (current.Score < min.Score || (current.Score == min.Score && current.Id < min.Id))
            {
                min = current;
            }
        }

        return min;
    }

    public static double AvrScore(Student[] students)
    {
        EnsureNotEmpty(students);

        return AverageScoreUnchecked(students);
    }

    public static double? ModeScore(Student[] students)
    {
        EnsureNotEmpty(students);

        var counts = new Dictionary<double, int>();
        foreach (var student in students)
        {
            if (counts.TryGetValue(student.Score, out var count))
            {
                counts[student.Score] = count + 1;
            }
            else
            {
                counts[student.Score] = 1;
            }
        }

        var maxFrequency = 0;
        double? mode = null;

        foreach (var (score, frequency) in counts)
        {
            if (frequency > maxFrequency)
            {
                maxFrequency = frequency;
                mode = score;
            }
            else if (frequency == maxFrequency && frequency > 1 && mode.HasValue && score > mode.Value)
            {
                mode = score;
            }
        }

        return maxFrequency > 1 ? mode : null;
    }

    public static double MedianScore(Student[] students)
    {
        EnsureNotEmpty(students);

        var scores = students.Select(s => s.Score).OrderBy(score => score).ToArray();
        var length = scores.Length;

        if (length % 2 == 1)
        {
            return scores[length / 2];
        }

        var upperMiddleIndex = length / 2;
        var lowerMiddleIndex = upperMiddleIndex - 1;
        return (scores[lowerMiddleIndex] + scores[upperMiddleIndex]) / 2.0;
    }

    public static double SDScore(Student[] students)
    {
        EnsureNotEmpty(students);

        var average = AverageScoreUnchecked(students);
        return SDScoreFromAverage(students, average);
    }

    public static StatisticsSummary Summarize(Student[] students)
    {
        EnsureNotEmpty(students);

        var average = AverageScoreUnchecked(students);
        var standardDeviation = SDScoreFromAverage(students, average);

        return new StatisticsSummary(
            MaxStudent(students),
            MinStudent(students),
            average,
            standardDeviation,
            ModeScore(students),
            MedianScore(students));
    }

    // Uses strict '>' comparisons for upper boundaries so equals fall to the next grade.
    // This avoids overlap: a score equal to a boundary is assigned the lower grade.
    // Example: score == avg + sd should be grade C, not B.
    public static string GetGrade(double score, double average, double sd)
    {
        if (score > average + (2 * sd))
        {
            return "A";
        }

        if (score > average + sd)
        {
            return "B";
        }

        if (score > average)
        {
            return "C";
        }

        if (score > average - sd)
        {
            return "D";
        }

        return "F";
    }

    private static void EnsureNotEmpty(Student[] students)
    {
        if (students is null || students.Length == 0)
        {
            throw new ArgumentException("Student list must not be null or empty.", nameof(students));
        }
    }

    private static double AverageScoreUnchecked(Student[] students)
    {
        double total = 0;
        foreach (var student in students)
        {
            total += student.Score;
        }

        return total / students.Length;
    }

    private static double SDScoreFromAverage(Student[] students, double average)
    {
        double total = 0;
        foreach (var student in students)
        {
            var diff = student.Score - average;
            total += diff * diff;
        }

        return Math.Sqrt(total / students.Length);
    }
}
