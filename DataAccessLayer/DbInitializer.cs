using Contracts;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Model;

namespace DataAccessLayer;

/// <summary>Безопасно создаёт/прикрепляет базу и заполняет пустую таблицу.</summary>
public static class DbInitializer
{
    public static void Init(DatabaseOptions options) => StorageErrors.Run(() =>
    {
        using var connection = new SqlConnection(options.MasterConnectionString);
        connection.Open();
        string resource = "Laba1:init:" + options.Database.ToUpperInvariant();
        using var acquire = connection.CreateCommand();
        acquire.CommandText = "DECLARE @result int; EXEC @result = sp_getapplock " +
            "@Resource = @resource, @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 15000; SELECT @result;";
        acquire.Parameters.AddWithValue("@resource", resource);
        if (Convert.ToInt32(acquire.ExecuteScalar()) < 0)
            throw new DataAccessException("База подготавливается другим экземпляром приложения. Повторите подключение позже.");
        try
        {
            EnsureDatabase(connection, options);
            using var db = new AppDbContext(options);
            db.Database.EnsureCreated();
            if (!db.Students.Any())
            {
                db.Students.AddRange(
                    new Student { Name = "Иван Иванов", Speciality = "Программирование", Group = "ПИ-21" },
                    new Student { Name = "Алексей Петров", Speciality = "Программирование", Group = "ПИ-21" },
                    new Student { Name = "Максим Сидоров", Speciality = "Информационные системы", Group = "ИС-22" },
                    new Student { Name = "Анна Смирнова", Speciality = "Экономика", Group = "ЭК-21" },
                    new Student { Name = "Дмитрий Кузнецов", Speciality = "Информационные системы", Group = "ИС-22" },
                    new Student { Name = "Мария Попова", Speciality = "Экономика", Group = "ЭК-21" },
                    new Student { Name = "Никита Волков", Speciality = "Программирование", Group = "ПИ-23" },
                    new Student { Name = "Екатерина Соколова", Speciality = "Информационные системы", Group = "ИС-22" },
                    new Student { Name = "Артём Морозов", Speciality = "Программирование", Group = "ПИ-23" },
                    new Student { Name = "Ольга Новикова", Speciality = "Экономика", Group = "ЭК-21" });
                db.SaveChanges();
            }
        }
        finally
        {
            // Session-блокировку освобождаем явно до возврата соединения в пул.
            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    using var release = connection.CreateCommand();
                    release.CommandText = "EXEC sp_releaseapplock @Resource = @resource, @LockOwner = 'Session'";
                    release.Parameters.AddWithValue("@resource", resource);
                    release.ExecuteNonQuery();
                }
            }
            catch (DbException ex) { Trace.TraceError(ex.ToString()); }
        }
        return 0;
    });

    private static void EnsureDatabase(SqlConnection connection, DatabaseOptions options)
    {
        using var find = connection.CreateCommand();
        find.CommandText = "SELECT physical_name FROM sys.master_files WHERE database_id = DB_ID(@name) AND type = 0";
        find.Parameters.AddWithValue("@name", options.Database);
        if (find.ExecuteScalar() is string attachedFile)
        {
            options.VerifyAttachedFile(attachedFile);
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(options.DbFile)!);
        using var create = connection.CreateCommand();
        create.CommandText = BuildCreateCommand(options, File.Exists(options.DbFile));
        create.ExecuteNonQuery();
    }

    private static string BuildCreateCommand(DatabaseOptions options, bool attachExistingFile)
    {
        string file = options.DbFile.Replace("'", "''");
        string log = Path.ChangeExtension(options.DbFile, null) + "_log.ldf";
        log = log.Replace("'", "''");
        string name = options.Database; // validated identifier
        return attachExistingFile
            ? $"CREATE DATABASE [{name}] ON (FILENAME = N'{file}') FOR ATTACH"
            : $"CREATE DATABASE [{name}] ON PRIMARY (NAME = N'StudentsData', FILENAME = N'{file}') " +
              $"LOG ON (NAME = N'StudentsLog', FILENAME = N'{log}')";
    }
}
