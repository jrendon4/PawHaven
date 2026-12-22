using System;
using System.IO;

namespace PawHaven.Services;

public static class DbConfig
{
    public static string ConnectionString { get; set; } = LoadConnectionString();

    private static string LoadConnectionString()
    {
        var env = Environment.GetEnvironmentVariable("PAWHAVEN_DB_CONN");
        if (!string.IsNullOrWhiteSpace(env))
            return env.Trim();

        string[] candidates =
        {
            Path.Combine(AppContext.BaseDirectory, "dbconfig.txt"),
            Path.Combine(Directory.GetCurrentDirectory(), "dbconfig.txt")
        };

        foreach (var path in candidates)
        {
            if (File.Exists(path))
            {
                var content = File.ReadAllText(path).Trim();
                if (!string.IsNullOrWhiteSpace(content))
                    return content;
            }
        }

        return "Server=localhost;Port=3306;Database=pawhavendb;Uid=root;Pwd=;";
    }
}