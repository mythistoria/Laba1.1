using DataAccessLayer;
using Microsoft.Data.SqlClient;
using Xunit;

namespace Tests;

public class DatabaseSettingsTests
{
    [Fact]
    public void Load_UsesConfigurationAndResolvesRelativeFile()
    {
        WithSettings("""{"Instance":"TestInstance","Database":"TestStudents","DataFile":"data/students.mdf"}""", path =>
        {
            var options = DbSettings.Load(path, _ => null);
            var connection = new SqlConnectionStringBuilder(options.ConnectionString);
            Assert.Equal(@"(LocalDB)\TestInstance", connection.DataSource);
            Assert.Equal("TestStudents", connection.InitialCatalog);
            Assert.Equal(Path.Combine(Path.GetDirectoryName(path)!, "data", "students.mdf"), options.DbFile);
            Assert.Equal("master", new SqlConnectionStringBuilder(options.MasterConnectionString).InitialCatalog);
        });
    }

    [Fact]
    public void Load_EnvironmentOverridesFile()
    {
        WithSettings("""{"Instance":"Old","Database":"OldDb"}""", path =>
        {
            var options = DbSettings.Load(path, key => key switch
            {
                "LABA_DB_INSTANCE" => "CustomInstance",
                "LABA_DB_DATABASE" => "CustomStudents",
                "LABA_DB_FILE" => "custom.mdf",
                _ => null
            });
            Assert.Equal("CustomInstance", options.Instance);
            Assert.Equal("CustomStudents", options.Database);
            Assert.Equal(Path.Combine(Path.GetDirectoryName(path)!, "custom.mdf"), options.DbFile);
        });
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{}")] // missing instance/database
    [InlineData("null")]
    [InlineData("{\"Instance\":\"Test\",\"Database\":\"master\"}")]
    [InlineData("{\"Instance\":\"Test\",\"Database\":\"Students\",\"DataFile\":\"/\"}")]
    [InlineData("{\"Instance\":\"Test\",\"Database\":\"Students\",\"DataFile\":\"students.txt\"}")]
    public void Load_InvalidSettingsGiveActionableError(string json)
    {
        WithSettings(json, path => Assert.Throws<DataAccessException>(() => DbSettings.Load(path, _ => null)));
    }

    [Fact]
    public void AttachedFile_ConflictIsRejectedWithoutTouchingFiles()
    {
        var options = new DatabaseOptions("Test", "Students", Path.Combine(Path.GetTempPath(), "requested.mdf"));
        Assert.Throws<DataAccessException>(() => options.VerifyAttachedFile(Path.Combine(Path.GetTempPath(), "other.mdf")));
        options.VerifyAttachedFile(options.DbFile);
    }

    [Fact]
    public void Load_MissingSettingsIsNotSilentlyReplaced()
    {
        Assert.Throws<DataAccessException>(() => DbSettings.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json"), _ => null));
    }

    [Fact]
    public void Load_InvalidSettingsPathIsReportedAsConfigurationError()
    {
        Assert.Throws<DataAccessException>(() => DbSettings.Load("\0", _ => null));
    }

    [Theory]
    [InlineData("Laba2Students", true)]
    [InlineData("OtherStudents", false)]
    public void Load_OnlyOriginalDatabaseReusesLegacyFile(string database, bool reuseLegacy)
    {
        WithSettings($$"""{"Instance":"Test","Database":"{{database}}"}""", path =>
        {
            string directory = Path.Combine(Path.GetDirectoryName(path)!, "DataAccessLayer");
            Directory.CreateDirectory(directory);
            string legacyFile = Path.Combine(directory, "Laba2DB.mdf");
            File.WriteAllText(legacyFile, "existing database placeholder");
            var options = DbSettings.Load(path, _ => null);
            Assert.Equal(reuseLegacy, options.DbFile == legacyFile);
        });
    }

    private static void WithSettings(string json, Action<string> assertion)
    {
        string directory = Path.Combine(Path.GetTempPath(), "laba-settings-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string path = Path.Combine(directory, "database.settings.json");
        File.WriteAllText(path, json);
        try { assertion(path); }
        finally { Directory.Delete(directory, true); }
    }
}
