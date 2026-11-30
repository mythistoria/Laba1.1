using Contracts;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DataAccessLayer;

public sealed class EfStudentRepository(DatabaseOptions options) : IRepository<Student>
{
    public int Add(Student item) => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        db.Students.Add(item);
        db.SaveChanges();
        return item.ID;
    });

    public List<Student> GetAll() => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        return db.Students.AsNoTracking().OrderBy(s => s.ID).ToList();
    });

    public Student? GetById(int id) => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        return db.Students.AsNoTracking().FirstOrDefault(s => s.ID == id);
    });

    public bool Delete(int id) => StorageErrors.Run(() =>
    {
        using var db = new AppDbContext(options);
        return db.Students.Where(s => s.ID == id).ExecuteDelete() == 1;
    });

    /// <inheritdoc />
    public void Save(Student item) => StorageErrors.Run(() =>
    {
        ArgumentNullException.ThrowIfNull(item);
        using var db = new AppDbContext(options);
        var stored = db.Students.SingleOrDefault(s => s.ID == item.ID)
            ?? throw new KeyNotFoundException("Студент не найден.");
        db.Entry(stored).CurrentValues.SetValues(item);
        db.SaveChanges();
        return true;
    });
}
