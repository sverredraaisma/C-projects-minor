namespace FileSystemCleaner.Test;

public class FileSystemCleanerTest : IDisposable
{
    private DirectoryInfo TestDirectory { get; } = Directory.CreateDirectory("./testDirectory");

    public void Dispose()
    {
        Directory.Delete("./testDirectory", true);
    }

    [Fact]
    public void FileSystemCleanerCanBeCreatedWithValidPathToDirectory()
    {
        // Act
        var sut = new FileSystemCleaner("./testDirectory");
        
        // Assert
        Assert.NotNull(sut); //checking that the constructor did not throw an exception
    }

    [Fact]
    public void FileSystemCleanerCanNotBeCreatedWithInvalidPathToDirectory()
    {
        // Act
        var act = () => new FileSystemCleaner("./invalidPath");
        
        // Assert
        Assert.Throws<DirectoryNotFoundException>(act); //checking that the constructor did throw an exception
    }
    
    [Fact]
    public void FileSystemCleanerCanFindDirectChildBinDirectories()
    {
        // Arrange
        var target = TestDirectory.CreateSubdirectory("bin");
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Contains(target.FullName, result.Targets.Select(d => d.FullName));
    }
    
    [Fact]
    public void FileSystemCleanerCanFindNestedBinDirectories()
    {
        // Arrange
        var target = TestDirectory.CreateSubdirectory("nestingFolder").CreateSubdirectory("bin");
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Contains(target.FullName, result.Targets.Select(d => d.FullName));
    }
    
    [Fact]
    public void FileSystemCleanerCanFindNestedBinDirectoriesWithMultipleLevels()
    {
        // Arrange
        var target = TestDirectory.CreateSubdirectory("nestingFolder").CreateSubdirectory("bin");
        var target2 = TestDirectory.CreateSubdirectory("bin");
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Contains(target.FullName, result.Targets.Select(d => d.FullName));
        Assert.Contains(target2.FullName, result.Targets.Select(d => d.FullName));
    }

    [Fact]
    public void FileSystemCleanerCanFindAllSuoFiles()
    {
        // Arrange
        var targetPath = Path.Combine(TestDirectory.FullName, "test.suo");
        var targetPath2 = Path.Combine(TestDirectory.CreateSubdirectory("nestingFolder").FullName, "test.suo");

        using (File.Create(targetPath));
        using (File.Create(targetPath2));
        
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Contains(targetPath, result.Targets.Select(d => d.FullName));
        Assert.Contains(targetPath2, result.Targets.Select(d => d.FullName));
    }

    [Fact]
    public void FileSystemCleanerCanFindAllTargets()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.suo");
        using (File.Create(fileTargetPath));
        var binTarget = TestDirectory.CreateSubdirectory("bin");
        var objTarget = TestDirectory.CreateSubdirectory("obj");
        var nodeModulesTarget = TestDirectory.CreateSubdirectory("node_modules");
        
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        //act
        var result = fileSystemCleaner.Results;
        
        //assert
        Assert.Contains(fileTargetPath, result.Targets.Select(d => d.FullName));
        Assert.Contains(binTarget.FullName, result.Targets.Select(d => d.FullName));
        Assert.Contains(objTarget.FullName, result.Targets.Select(d => d.FullName));
        Assert.Contains(nodeModulesTarget.FullName, result.Targets.Select(d => d.FullName));
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizeWithEmptyDirectory()
    {
        // Arrange
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(0, result.TargetSizeInBytes);
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizeWithTargetFile()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.suo");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(1, result.TargetSizeInBytes);
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizeWithTargetFileInFolder()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.CreateSubdirectory("bin").FullName, "test.txt");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(1, result.TargetSizeInBytes);
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizeTotalSizeWithFileInFolder()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.txt");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(1, result.TotalSizeInBytes);
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizePercentageWithNoTargets()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.txt");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(0, result.PercentOfTargetSize);
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizePercentageWithOnlyTargets()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.suo");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(100d, result.PercentOfTargetSize);
    }
    
    [Fact]
    public void FileSystemCleanerReturnsCorrectSizePercentageWithTargetsAndFile()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.suo");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileTargetPath2 = Path.Combine(TestDirectory.FullName, "test.txt");
        using (var targetFile = File.Create(fileTargetPath2))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        var result = fileSystemCleaner.Results;
        
        // Assert
        Assert.Equal(50d, result.PercentOfTargetSize);
    }
    
    [Fact]
    public void FileSystemCleanerCanDeleteTargetFile()
    {
        // Arrange
        var fileTargetPath = Path.Combine(TestDirectory.FullName, "test.suo");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        fileSystemCleaner.DeleteTargets();
        
        // Assert
        Assert.False(File.Exists(fileTargetPath));
    }
    
    [Fact]
    public void FileSystemCleanerCanDeleteTargetFolder()
    {
        // Arrange
        var binTarget = TestDirectory.CreateSubdirectory("bin");
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        fileSystemCleaner.DeleteTargets();
        
        // Assert
        Assert.False(Directory.Exists(binTarget.FullName));
    }
    
    [Fact]
    public void FileSystemCleanerCanDeleteTargetFolderWithFilesInFolder()
    {
        // Arrange
        var binTarget = TestDirectory.CreateSubdirectory("bin");
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        var fileTargetPath = Path.Combine(binTarget.FullName, "test.txt");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        
        // Act
        fileSystemCleaner.DeleteTargets();
        
        // Assert
        Assert.False(Directory.Exists(binTarget.FullName));
    }

    [Fact]
    public void FileSystemCleanerCanDeleteTargetFileAndFolder()
    {
        // Arrange
        var binTarget = TestDirectory.CreateSubdirectory("bin");
        var fileTargetPath = Path.Combine(binTarget.FullName, "test.suo");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        // Act
        fileSystemCleaner.DeleteTargets();
        
        // Assert
        Assert.False(Directory.Exists(binTarget.FullName));
        Assert.False(File.Exists(fileTargetPath));
        Assert.Empty(TestDirectory.GetFiles());
    }
    
    [Fact]
    public void FileSystemCleanerOnlyDeletesTargets()
    {
        // Arrange
        var otherFolder = TestDirectory.CreateSubdirectory("otherFolder");
        var otherFilePath = Path.Combine(TestDirectory.FullName, "test.txt");
        using (var targetFile = File.Create(otherFilePath))
        {
            targetFile.Write([1]);
        }
        var binTarget = TestDirectory.CreateSubdirectory("bin");
        var fileTargetPath = Path.Combine(binTarget.FullName, "test.suo");
        using (var targetFile = File.Create(fileTargetPath))
        {
            targetFile.Write([1]);
        }
        var fileSystemCleaner = new FileSystemCleaner("./testDirectory");
        
        //Act
        fileSystemCleaner.DeleteTargets();
        
        //Assert
        Assert.False(Directory.Exists(binTarget.FullName));
        Assert.False(File.Exists(fileTargetPath));
        Assert.True(Directory.Exists(otherFolder.FullName));
        Assert.True(File.Exists(otherFilePath));
    }
}