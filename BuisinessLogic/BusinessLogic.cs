using System.Diagnostics;
using System.Globalization;
using Contracts;
using Model;

namespace BL;

/// <summary>Правила обработки студентов, общие для обоих интерфейсов.</summary>
public class BusinessLogic
{
    private readonly IRepository<Student> repository;

    /// <summary>Создаёт бизнес-логику с репозиторием, переданным извне.</summary>
    /// <param name="repository">Репозиторий для чтения и сохранения студентов.</param>
    public BusinessLogic(IRepository<Student> repository)
    {
        this.repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public OperationResult AddStudent(string? name, string? speciality, string? group)
    {
        name = name?.Trim() ?? "";
        speciality = speciality?.Trim() ?? "";
        group = group?.Trim() ?? "";
        var error = StudentRules.Validate(name, speciality, group);
        if (error != null) return error;
        Execute(() => repository.Add(new Student { Name = name, Speciality = speciality, Group = group }), true);
        return new OperationResult(true);
    }

    /// <summary>Удаляет переданный ID; false означает, что такой записи уже нет.</summary>
    public bool DeleteStudent(int id) => id > 0 && Execute(() => repository.Delete(id), true);

    /// <summary>Строки [ФИО, специальность, группа, ID]. Интерфейсам не нужен Model.Student.</summary>
    public string[][] GetStudents() => Execute(() => repository.GetAll()
        .Select(s => new[] { s.Name, s.Speciality, s.Group, s.ID.ToString(CultureInfo.InvariantCulture) })
        .ToArray());

    public Dictionary<string, int> GetHistogram() => Execute(() => repository.GetAll()
        .GroupBy(s => s.Speciality)
        .ToDictionary(g => g.Key, g => g.Count()));

    private static T Execute<T>(Func<T> operation, bool writesData = false)
    {
        try
        {
            return operation();
        }
        catch (DataAccessException ex)
        {
            Trace.TraceError(ex.ToString());
            string message = writesData
                ? "Не удалось получить подтверждение записи в базу. Обновите список перед повтором: изменение могло сохраниться."
                : "Не удалось прочитать данные. Проверьте подключение к базе и повторите попытку.";
            throw new StorageUnavailableException(message, ex);
        }
    }
}
