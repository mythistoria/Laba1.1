using Dapper;
using Microsoft.Data.SqlClient;
using Model;

namespace DataAccessLayer;

public sealed class DapperStudentRepository(DatabaseOptions options) : IRepository<Student>
{
    private const string SelectSql = "SELECT Id, Name, Speciality, GroupName AS [Group] FROM Students";

    public int Create(Student item) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        const string sql = "INSERT INTO Students (Name, Speciality, GroupName) " +
                           "VALUES (@Name, @Speciality, @Group); SELECT CAST(SCOPE_IDENTITY() AS int);";
        item.Id = connection.QuerySingle<int>(sql, item);
        return item.Id;
    });

    public List<Student> ReadAll() => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        return connection.Query<Student>(SelectSql + " ORDER BY Id").ToList();
    });

    public Student? ReadById(int id) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        return connection.QueryFirstOrDefault<Student>(SelectSql + " WHERE Id = @id", new { id });
    });

    public bool Delete(int id) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        return connection.Execute("DELETE FROM Students WHERE Id = @id", new { id }) == 1;
    });
}
