using Contracts;
using Dapper;
using Microsoft.Data.SqlClient;
using Model;

namespace DataAccessLayer;

public sealed class DapperStudentRepository(DatabaseOptions options) : IRepository<Student>
{
    private const string SelectSql = "SELECT Id AS ID, Name, Speciality, GroupName AS [Group] FROM Students";

    public int Add(Student item) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        const string sql = "INSERT INTO Students (Name, Speciality, GroupName) " +
                           "VALUES (@Name, @Speciality, @Group); SELECT CAST(SCOPE_IDENTITY() AS int);";
        item.ID = connection.QuerySingle<int>(sql, item);
        return item.ID;
    });

    public List<Student> GetAll() => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        return connection.Query<Student>(SelectSql + " ORDER BY Id").ToList();
    });

    public Student? GetById(int id) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        return connection.QueryFirstOrDefault<Student>(SelectSql + " WHERE Id = @id", new { id });
    });

    public bool Delete(int id) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.ConnectionString);
        return connection.Execute("DELETE FROM Students WHERE Id = @id", new { id }) == 1;
    });

    /// <inheritdoc />
    public void Save(Student item) => StorageErrors.Run(() =>
    {
        ArgumentNullException.ThrowIfNull(item);
        using var connection = new SqlConnection(options.ConnectionString);
        const string sql = "UPDATE Students SET Name = @Name, Speciality = @Speciality, GroupName = @Group WHERE Id = @ID";
        if (connection.Execute(sql, item) != 1)
            throw new KeyNotFoundException("Студент не найден.");
        return true;
    });
}
