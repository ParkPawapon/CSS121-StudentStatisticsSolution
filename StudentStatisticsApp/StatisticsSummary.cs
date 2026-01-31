namespace StudentStatisticsApp;

public sealed record StatisticsSummary(
    Student MaxStudent,
    Student MinStudent,
    double Average,
    double StandardDeviation,
    double? Mode,
    double Median);
