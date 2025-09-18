namespace FileSystemCleaner;

record FileSystemCleanerResults(
    FileSystemInfo[] Targets,
    long TotalSizeInBytes,
    long TargetSizeInBytes,
    double PercentOfTargetSize
);