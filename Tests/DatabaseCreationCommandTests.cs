using System.Text.RegularExpressions;
using DataAccessLayer;
using Xunit;

namespace Tests;

public class DatabaseCreationCommandTests
{
    [Theory]
    [InlineData(10)]
    [InlineData(128)]
    public void NewDatabase_UsesDistinctLogicalFileNamesWithinSqlLimits(int databaseNameLength)
    {
        var options = new DatabaseOptions("Test", new string('A', databaseNameLength), Path.Combine(Path.GetTempPath(), "students.mdf"));
        string sql = DbInitializer.BuildCreateCommand(options, false);
        var names = Regex.Matches(sql, @"(?<!FILE)NAME = N'([^']+)'")
            .Select(match => match.Groups[1].Value).ToArray();
        Assert.Equal(2, names.Length);
        Assert.NotEqual(names[0], names[1]);
        Assert.All(names, name => Assert.InRange(name.Length, 1, 128));
        Assert.StartsWith($"CREATE DATABASE [{options.Database}]", sql);
    }

    [Fact]
    public void ExistingFile_IsAttachedWithQuotedPath()
    {
        var options = new DatabaseOptions("Test", "Students", Path.Combine(Path.GetTempPath(), "student's.mdf"));
        string sql = DbInitializer.BuildCreateCommand(options, true);
        Assert.Contains("student''s.mdf", sql);
        Assert.EndsWith("FOR ATTACH", sql);
        Assert.DoesNotContain("LOG ON", sql);
    }
}
