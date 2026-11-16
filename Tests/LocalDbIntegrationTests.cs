using DataAccessLayer;
using Microsoft.Data.SqlClient;
using Model;
using Xunit;

namespace Tests;

public class LocalDbIntegrationTests
{
    [LocalDbFact]
    public async Task Initialization_ConcurrentAndRepeated_DoesNotDuplicateSeed()
    {
        using var database = new TestDatabase();
        await Task.WhenAll(Task.Run(() => DbInitializer.Init(database.Options)),
            Task.Run(() => DbInitializer.Init(database.Options)));
        DbInitializer.Init(database.Options);
        Assert.Equal(10, new EfStudentRepository(database.Options).ReadAll().Count);
    }

    [LocalDbFact]
    public void Initialization_FileConflictPreservesOriginalDatabase()
    {
        using var database = new TestDatabase();
        DbInitializer.Init(database.Options);
        var conflicting = new DatabaseOptions(database.Options.Instance, database.Options.Database,
            Path.Combine(database.Directory, "other.mdf"));
        Assert.Throws<DataAccessException>(() => DbInitializer.Init(conflicting));
        Assert.Equal(10, new DapperStudentRepository(database.Options).ReadAll().Count);
        Assert.False(File.Exists(conflicting.DbFile));
    }

    [LocalDbFact]
    public void BothRepositories_UseSameIdsAndConfirmActualDeletion()
    {
        using var database = new TestDatabase();
        DbInitializer.Init(database.Options);
        IRepository<Student>[] repositories = [new EfStudentRepository(database.Options), new DapperStudentRepository(database.Options)];
        foreach (var repository in repositories)
        {
            int id = repository.Create(new Student { Name = "Тест", Speciality = "ПИ", Group = "21" });
            Assert.True(id > 0);
            Assert.Equal("Тест", repository.ReadById(id)?.Name);
            Assert.True(repository.Delete(id));
            Assert.False(repository.Delete(id));
            Assert.Null(repository.ReadById(id));
        }
    }

    private sealed class LocalDbFactAttribute : FactAttribute
    {
        public LocalDbFactAttribute()
        {
            if (!OperatingSystem.IsWindows()) Skip = "SQL Server LocalDB требует Windows.";
            else if (Environment.GetEnvironmentVariable("LABA_RUN_DB_TESTS") != "1")
                Skip = "Установите LABA_RUN_DB_TESTS=1 для запуска на отдельной временной базе.";
        }
    }

    private sealed class TestDatabase : IDisposable
    {
        public string Directory { get; } = Path.Combine(Path.GetTempPath(), "laba-db-tests-" + Guid.NewGuid().ToString("N"));
        public DatabaseOptions Options { get; }

        public TestDatabase()
        {
            System.IO.Directory.CreateDirectory(Directory);
            Options = new DatabaseOptions(Environment.GetEnvironmentVariable("LABA_TEST_DB_INSTANCE") ?? "MSSQLLocalDB",
                "LabaTests_" + Guid.NewGuid().ToString("N"), Path.Combine(Directory, "Students.mdf"));
        }

        public void Dispose()
        {
            // Удаляется исключительно база с уникальным именем, созданная этим тестом.
            if (!Options.Database.StartsWith("LabaTests_", StringComparison.Ordinal))
                throw new InvalidOperationException("Недопустимое имя тестовой базы.");
            SqlConnection.ClearAllPools();
            using var connection = new SqlConnection(Options.MasterConnectionString);
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = $"IF DB_ID(N'{Options.Database}') IS NOT NULL BEGIN " +
                $"ALTER DATABASE [{Options.Database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{Options.Database}]; END";
            command.ExecuteNonQuery();
            SqlConnection.ClearAllPools();
            System.IO.Directory.Delete(Directory, true);
        }
    }
}
