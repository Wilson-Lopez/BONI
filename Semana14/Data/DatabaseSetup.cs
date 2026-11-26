using Microsoft.Data.SqlClient;

namespace Semana14.Data;

/// <summary>
/// Busca un SQL Server disponible en la PC, para que el proyecto funcione
/// al clonarlo sin tener que editar appsettings.json.
/// </summary>
public static class DatabaseSetup
{
    // Servidores que se prueban si el de appsettings.json no responde
    private static readonly string[] CommonServers =
    {
        @"localhost\SQLEXPRESS",    // SQL Server Express
        "localhost",                // SQL Server (instancia por defecto)
        @"(localdb)\MSSQLLocalDB"   // LocalDB (viene con Visual Studio)
    };

    /// <summary>
    /// Devuelve la cadena de conexión con el primer servidor que responda:
    /// primero el de appsettings.json y luego los servidores comunes.
    /// </summary>
    public static string FindConnectionString(string configured)
    {
        var configuredServer = new SqlConnectionStringBuilder(configured).DataSource;

        var servers = new[] { configuredServer }
            .Concat(CommonServers)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var server in servers)
        {
            var candidate = new SqlConnectionStringBuilder(configured) { DataSource = server };

            if (CanConnect(candidate.ConnectionString))
            {
                Console.WriteLine($"SQL Server encontrado: {server} (base de datos: {candidate.InitialCatalog})");
                return candidate.ConnectionString;
            }
        }

        throw new InvalidOperationException(
            "No se encontró SQL Server en esta PC. Instala SQL Server Express " +
            "(https://www.microsoft.com/es-es/sql-server/sql-server-downloads) " +
            "o escribe el nombre de tu servidor en appsettings.json " +
            "(ConnectionStrings > FacturacionConnection > Server=...).");
    }

    private static bool CanConnect(string connectionString)
    {
        // Se prueba contra "master" porque FacturacionDB puede no existir todavía
        var test = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master",
            ConnectTimeout = 5,
            Pooling = false
        };

        try
        {
            using var connection = new SqlConnection(test.ConnectionString);
            connection.Open();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
