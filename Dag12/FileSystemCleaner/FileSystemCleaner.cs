namespace FileSystemCleaner;

class FileSystemCleaner
{
    private DirectoryInfo _targetFolder;
    private FileSystemCleanerResults? _results;

    public FileSystemCleanerResults Results
    {
        get
        {
            if (_results == null)
            {
                _results = FindAllTargets();
            }
            return _results;
        }
        set => _results = value;
    }
    
    public FileSystemCleaner(string path)
    {
        _targetFolder = new DirectoryInfo(path);
        if (!_targetFolder.Exists) throw new DirectoryNotFoundException();
    }

    public FileSystemCleanerResults FindAllTargets()
    {
        var suoFiles = _targetFolder.GetFiles("*.suo", SearchOption.AllDirectories);
        var binDirectories = _targetFolder.GetDirectories("bin", SearchOption.AllDirectories);
        var objDirectories = _targetFolder.GetDirectories("obj", SearchOption.AllDirectories);
        var nodeModulesDirectories = _targetFolder.GetDirectories("node_modules", SearchOption.AllDirectories);
        
        var targetSizeInBytes = (suoFiles.Length == 0 ? 0 : suoFiles.Sum(f => f.Length)) + 
                                binDirectories.Sum(GetDirectorySize) +
                                objDirectories.Sum(GetDirectorySize) + 
                                nodeModulesDirectories.Sum(GetDirectorySize);
        
        
        var totalSizeInBytes = GetDirectorySize(_targetFolder);
        
        var percentOfTargetSize = targetSizeInBytes / (double) totalSizeInBytes * 100;
        
        return new FileSystemCleanerResults(
                [..suoFiles, ..binDirectories, ..objDirectories, ..nodeModulesDirectories], 
                totalSizeInBytes, 
                targetSizeInBytes, 
                percentOfTargetSize
            );
    }
    
    private long GetDirectorySize(DirectoryInfo directory)
    {
        var files = directory.GetFiles("*.*", SearchOption.AllDirectories);
        return files.Length == 0 ? 0 : files.Sum(f => f.Length);
    }

    public void DeleteTargets()
    {
        foreach (var fileSystemInfo in Results.Targets)
        {
            try
            {
                if (fileSystemInfo is DirectoryInfo directoryInfo) directoryInfo.Delete(true);
                else fileSystemInfo.Delete();
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
}