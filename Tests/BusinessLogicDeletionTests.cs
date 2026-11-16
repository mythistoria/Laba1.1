using BL;
using Model;
using Tests.Fakes;
using Xunit;

namespace Tests;

public class BusinessLogicDeletionTests
{
    private static BusinessLogic CreateLogic(StudentRepositoryFake repository) =>
        new(repository);

    [Fact]
    public void GetStudents_PreservesDatabaseIds()
    {
        var repository = CreateRepository();
        var rows = CreateLogic(repository).GetStudents();
        Assert.Equal(new[] { "Иван", "ПИ", "21", "10" }, rows[0]);
        Assert.Equal(new[] { "Алексей", "ИС", "22", "42" }, rows[1]);
    }

    [Fact]
    public void DeleteStudent_DeletesOnlyRequestedId()
    {
        var repository = CreateRepository();
        var logic = CreateLogic(repository);
        Assert.True(logic.DeleteStudent(42));
        Assert.Equal(10, Assert.Single(repository.Students).Id);
    }

    [Fact]
    public void DeleteStudent_StaleSelectionNeverDeletesAnotherStudent()
    {
        var repository = CreateRepository();
        var logic = CreateLogic(repository);
        logic.GetStudents();
        repository.Students.RemoveAt(0); // another application deleted Ivan
        Assert.True(logic.DeleteStudent(42));
        Assert.Empty(repository.Students);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(99)]
    public void DeleteStudent_MissingIdReturnsFalse(int id)
    {
        var repository = CreateRepository();
        Assert.False(CreateLogic(repository).DeleteStudent(id));
        Assert.Equal(2, repository.Students.Count);
    }

    [Fact]
    public void DeleteStudent_AlreadyDeletedReturnsFalse()
    {
        var logic = CreateLogic(CreateRepository());
        Assert.True(logic.DeleteStudent(42));
        Assert.False(logic.DeleteStudent(42));
    }

    private static StudentRepositoryFake CreateRepository()
    {
        var repository = new StudentRepositoryFake();
        repository.Students.AddRange([
            new Student { Id = 10, Name = "Иван", Speciality = "ПИ", Group = "21" },
            new Student { Id = 42, Name = "Алексей", Speciality = "ИС", Group = "22" }
        ]);
        return repository;
    }
}
