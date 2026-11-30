# Инверсия зависимостей в Viacheslav

`BuisinessLogic` теперь ссылается на `Contracts` и `Model`. Бизнес-логика получает репозиторий через конструктор. `AppStartup` подготавливает базу и регистрирует выбранную реализацию в Ninject.

Стрелки показывают ссылки между проектами. Для ясности на схемах опущен `Model` и прямые ссылки запуска на контракты.

```mermaid
flowchart LR
    subgraph Before["До"]
        direction TB
        U1["Консоль / WinForms"] --> B1["BuisinessLogic + фабрика"]
        B1 --> D1["DataAccessLayer + IRepository"]
    end
    subgraph After["После"]
        direction TB
        U2["Консоль / WinForms"] --> B2["BuisinessLogic"]
        U2 --> A2["AppStartup + Ninject"]
        A2 --> B2
        A2 --> D2["DataAccessLayer"]
        B2 --> C2["Contracts"]
        D2 --> C2
    end
    Before ~~~ After
```

- `Contracts` содержит `IRepository<T>` и общее исключение хранения. `Student` реализует `IDomainObject`. Свойство `ID` сопоставляется с прежней колонкой `Id`.
- `SimpleConfigModule` регистрирует EF Core или Dapper. Подготовка БД вынесена в `ApplicationStartup` и запоминается после первого успеха в процессе. После ошибки возможна новая попытка.
- В `Viacheslav` сохранены прежние настройки подключения, удаление по ID, формат строк таблицы и обработка ошибок. Эта ветка содержала собственную фабрику, поэтому настройка Ninject адаптирована к её репозиториям и `DatabaseOptions`.
- В C# обновлены XML-комментарии `<summary>`, `<param>`, `<typeparam>` и `<returns>` для изменённых контрактов и точек запуска.

## Что проверено

- Отдельная сборка BL и сборка всего решения прошли без ошибок и предупреждений.
- Проверены ссылки проектов. BL напрямую зависит только от `Contracts` и `Model`.
- Временная проверка без БД подтвердила, что Ninject передаёт в конструктор `BusinessLogic` нужный объект в обоих режимах.
- Для проверки реального подключения, запросов и переключения в WinForms остаётся запуск на Windows с LocalDB.
