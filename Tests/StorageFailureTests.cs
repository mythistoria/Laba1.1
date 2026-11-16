using BL;
using DataAccessLayer;
using Tests.Fakes;
using Xunit;

namespace Tests;

public class StorageFailureTests
{
    [Fact]
    public void SuccessfulWrite_IsNotRepeatedWhenSubsequentReadFails()
    {
        var repository = new StudentRepositoryFake();
        var logic = new BusinessLogic(repository);
        Assert.True(logic.AddStudent("Иван", "ПИ", "21").Success);
        repository.Failure = new DataAccessException("Чтение недоступно");
        Assert.Throws<StorageUnavailableException>(() => logic.GetStudents());
        Assert.Single(repository.Students);
    }

    [Theory]
    [InlineData("read")]
    [InlineData("add")]
    [InlineData("delete")]
    [InlineData("histogram")]
    public void StorageFailure_IsExposedAsBusinessLogicError(string operation)
    {
        var failure = new DataAccessException("База недоступна", new IOException("connection lost"));
        var logic = new BusinessLogic(new StudentRepositoryFake { Failure = failure });
        var error = Assert.Throws<StorageUnavailableException>(() => Invoke(logic, operation));
        Assert.Same(failure, error.InnerException);
        Assert.DoesNotContain("connection lost", error.Message);
    }

    [Fact]
    public void ProgrammingErrors_AreNotDisguisedAsConnectionErrors()
    {
        var logic = new BusinessLogic(new StudentRepositoryFake { Failure = new InvalidOperationException("bug") });
        Assert.Throws<InvalidOperationException>(() => logic.GetStudents());
    }

    private static void Invoke(BusinessLogic logic, string operation)
    {
        switch (operation)
        {
            case "read": logic.GetStudents(); break;
            case "add": logic.AddStudent("Иван", "ПИ", "21"); break;
            case "delete": logic.DeleteStudent(10); break;
            case "histogram": logic.GetHistogram(); break;
        }
    }
}
