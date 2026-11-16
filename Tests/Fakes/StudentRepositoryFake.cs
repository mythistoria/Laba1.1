using DataAccessLayer;
using Model;

namespace Tests.Fakes;

internal sealed class StudentRepositoryFake : IRepository<Student>
{
    public List<Student> Students { get; } = [];
    public Exception? Failure { get; set; }
    public int ReadCount { get; private set; }

    public int Create(Student item)
    {
        ThrowIfFailed();
        item.Id = Students.Count == 0 ? 10 : Students.Max(s => s.Id) + 1;
        Students.Add(item);
        return item.Id;
    }

    public List<Student> ReadAll()
    {
        ThrowIfFailed();
        ReadCount++;
        return Students.OrderBy(s => s.Id).ToList();
    }

    public Student? ReadById(int id)
    {
        ThrowIfFailed();
        return Students.Find(s => s.Id == id);
    }

    public bool Delete(int id)
    {
        ThrowIfFailed();
        return Students.RemoveAll(s => s.Id == id) == 1;
    }

    private void ThrowIfFailed()
    {
        if (Failure != null) throw Failure;
    }
}
