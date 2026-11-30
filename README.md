# Лабораторная работа №4 — MVP

Приложение «Деканат» показывает студентов, добавляет их и удаляет выбранную строку по ID. Данные хранятся в памяти и очищаются при завершении программы.

| Проект | Ответственность |
|---|---|
| Model | Доменный объект Student, проверка данных, список и событие StudentsChanged. |
| Presenter | Связь модели и окна через IStudentModel и IStudentView. |
| WinFormsApp1 | Одно окно с полями, таблицей и кнопками. |

```mermaid
flowchart LR
    Start["Program.Main"] -->|"Передаёт фабрику окна"| P["StudentPresenter"]
    V["Form1"] -->|"AddRequested / DeleteRequested"| P
    P -->|"AddStudent / DeleteStudent"| M["StudentModel"]
    M -->|"StudentsChanged"| P
    P -->|"ShowStudents / ShowError"| V
```

На Windows с .NET 10 выполните `dotnet run --project WinFormsApp1`.
Для проверки компиляции решения на macOS выполните `dotnet build Laba1.sln -p:EnableWindowsTargeting=true`.

[План работы](docs/superpowers/plans/lab-4-mvp.md)
