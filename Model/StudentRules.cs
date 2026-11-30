namespace Model;

public static class StudentRules
{
    public const int NameMaxLength = 200;
    public const int SpecialityMaxLength = 200;
    public const int GroupMaxLength = 50;

    internal static OperationResult? Validate(string name, string speciality, string group)
    {
        foreach (var (value, field, label, limit) in new[]
        {
            (name, "Name", "ФИО", NameMaxLength),
            (speciality, "Speciality", "Специальность", SpecialityMaxLength),
            (group, "Group", "Группа", GroupMaxLength)
        })
        {
            if (string.IsNullOrWhiteSpace(value))
                return new OperationResult(false, field, $"Заполните поле «{label}».");
            if (value.Length > limit)
                return new OperationResult(false, field, $"Поле «{label}»: не более {limit} символов.");
        }
        return null;
    }
}
