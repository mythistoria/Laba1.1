namespace Presenter;

/// <summary>Данные одной строки таблицы студентов.</summary>
/// <param name="ID">Стабильный идентификатор студента.</param>
/// <param name="Name">ФИО студента.</param>
/// <param name="Speciality">Специальность.</param>
/// <param name="Group">Номер или название учебной группы.</param>
public sealed record StudentRow(int ID, string Name, string Speciality, string Group);
