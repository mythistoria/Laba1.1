using BL;
using Tests.Fakes;
using Xunit;

namespace Tests;

public class StudentValidationTests
{
    [Theory]
    [InlineData(200, 200, 50)]
    [InlineData(1, 1, 1)]
    public void AddStudent_AcceptsBoundaryLengths(int nameLength, int specialityLength, int groupLength)
    {
        var repository = new StudentRepositoryFake();
        var result = new BusinessLogic(repository).AddStudent(
            new string('А', nameLength), new string('Б', specialityLength), new string('В', groupLength));
        Assert.True(result.Success);
        Assert.Single(repository.Students);
    }

    [Theory]
    [InlineData(null, "ПИ", "21", "Name")]
    [InlineData(" ", "ПИ", "21", "Name")]
    [InlineData("Иван", "\t", "21", "Speciality")]
    [InlineData("Иван", "ПИ", "", "Group")]
    public void AddStudent_IdentifiesEmptyField(string? name, string? speciality, string? group, string field)
    {
        var repository = new StudentRepositoryFake();
        var result = new BusinessLogic(repository).AddStudent(name, speciality, group);
        Assert.False(result.Success);
        Assert.Equal(field, result.Field);
        Assert.False(string.IsNullOrWhiteSpace(result.Error));
        Assert.Empty(repository.Students);
    }

    [Theory]
    [InlineData(201, 10, 10)]
    [InlineData(10, 201, 10)]
    [InlineData(10, 10, 51)]
    public void AddStudent_RejectsTooLongFields(int nameLength, int specialityLength, int groupLength)
    {
        var repository = new StudentRepositoryFake();
        var result = new BusinessLogic(repository).AddStudent(
            new string('А', nameLength), new string('Б', specialityLength), new string('В', groupLength));
        Assert.False(result.Success);
        Assert.Empty(repository.Students);
    }

    [Fact]
    public void AddStudent_TrimsAllFields()
    {
        var repository = new StudentRepositoryFake();
        Assert.True(new BusinessLogic(repository).AddStudent(" Иван ", " ПИ ", " 21 ").Success);
        var student = Assert.Single(repository.Students);
        Assert.Equal("Иван", student.Name);
        Assert.Equal("ПИ", student.Speciality);
        Assert.Equal("21", student.Group);
    }
}
