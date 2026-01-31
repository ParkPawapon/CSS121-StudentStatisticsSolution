using System;

namespace StudentStatisticsApp;

public readonly struct Student
{
    public int Id { get; }
    public string Name { get; }
    public double Score { get; }

    public Student(int id, string name, double score)
    {
        if (id < 1 || id > 10)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id must be between 1 and 10.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");
        }

        Id = id;
        Name = name;
        Score = score;
    }
}
