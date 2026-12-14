namespace View;

/// <summary>Передаёт значения полей при запросе на добавление.</summary>
/// <param name="data">ФИО, специальность и группа. Все три значения передаются как строки.</param>
public delegate void AddDataDelegate(IEnumerable<object> data);

/// <summary>Передаёт позицию выбранной строки при запросе на удаление.</summary>
/// <param name="index">Позиция строки в отображаемом списке, начиная с нуля.</param>
public delegate void DeleteDataDelegate(int index);

/// <summary>Публикует действия пользователя и отображает полученные данные.</summary>
public interface IView
{
    /// <summary>Возникает при запросе пользователя на добавление студента.</summary>
    event AddDataDelegate? AddDataEvent;

    /// <summary>Возникает при запросе пользователя на удаление выбранной строки.</summary>
    event DeleteDataDelegate? DeleteDataEvent;

    /// <summary>Заменяет отображаемый список полученными строками.</summary>
    /// <param name="data">Строки в порядке отображения. Каждая строка содержит ID, ФИО, специальность и группу.</param>
    void RedrawForm(IEnumerable<IEnumerable<object>> data);

    /// <summary>Показывает сообщение об ошибке в форме.</summary>
    /// <param name="message">Текст для пользователя.</param>
    void ShowError(string message);
}
