using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public sealed class EfStudentRepository(DatabaseOptions options) : IRepository<Student>
{
    public int Create(Student item) => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        db.Students.Add(item);
        db.SaveChanges();
        return item.Id;
    });

    public List<Student> ReadAll() => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        return db.Students.AsNoTracking().OrderBy(s => s.Id).ToList();
    });

    public Student? ReadById(int id) => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        return db.Students.AsNoTracking().FirstOrDefault(s => s.Id == id);
    });

    public bool Delete(int id) => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        return db.Students.Where(s => s.Id == id).ExecuteDelete() == 1;
    });
}
