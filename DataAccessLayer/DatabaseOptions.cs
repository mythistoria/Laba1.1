using Contracts;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer;

/// <summary>Один неизменяемый набор параметров для инициализатора, EF и Dapper.</summary>
public sealed class DatabaseOptions
{
    public string Instance { get; }
    public string Database { get; }
    public string DbFile { get; }
    public string ConnectionString => BuildConnectionString(Database);
    public string MasterConnectionString => BuildConnectionString("master");

    public DatabaseOptions(string instance, string database, string dbFile)
    {
        if (!IsValidName(instance) || !IsValidName(database) ||
            new[] { "master", "model", "msdb", "tempdb" }.Contains(database, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Укажите имя экземпляра и пользовательской базы: буквы, цифры, '_' или '-'; не более 128 символов.");
        ArgumentException.ThrowIfNullOrWhiteSpace(dbFile);
        Instance = instance;
        Database = database;
        DbFile = Path.GetFullPath(dbFile);
        if (!string.Equals(Path.GetExtension(DbFile), ".mdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("DataFile должен указывать на файл базы с расширением .mdf.");
    }

    public void VerifyAttachedFile(string attachedFile)
    {
        if (!string.Equals(Path.GetFullPath(attachedFile), DbFile, StringComparison.OrdinalIgnoreCase))
            throw new DataAccessException(
                $"База «{Database}» уже использует файл «{attachedFile}». " +
                "Она не была откреплена. Укажите этот файл в LABA_DB_FILE или выберите другое имя LABA_DB_DATABASE.");
    }

    private string BuildConnectionString(string database) => new SqlConnectionStringBuilder
    {
        DataSource = $@"(LocalDB)\{Instance}",
        InitialCatalog = database,
        IntegratedSecurity = true,
        TrustServerCertificate = true,
        ConnectTimeout = 15
    }.ConnectionString;

    private static bool IsValidName(string? name) => !string.IsNullOrWhiteSpace(name) && name.Length <= 128 &&
        name.All(c => char.IsLetterOrDigit(c) || c is '_' or '-');
}
