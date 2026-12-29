using System.Text.Json;
using Microsoft.Data.Sqlite;
using computer_market.Domain;

namespace computer_market.Infrastructure;

public class SqliteCompRepo : ICompRepo
{
    private readonly string _connectionString;

    public SqliteCompRepo(string databasePath)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();
    }

    public void Initialize()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Components (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Category TEXT NOT NULL,
                PriceKopecks INTEGER NOT NULL
            );
            """;
        command.ExecuteNonQuery();

        command.CommandText = "PRAGMA table_info(Components);";
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var reader = command.ExecuteReader())
        {
            while (reader.Read())
                existing.Add(reader.GetString(1));
        }

        (string Name, string Type)[] columns =
        [
            ("Socket", "TEXT"),
            ("MemoryType", "TEXT"),
            ("MotherboardFormFactor", "TEXT"),
            ("StorageInterface", "TEXT"),
            ("PerformanceScore", "INTEGER"),
            ("MemoryCapacityGb", "INTEGER"),
            ("MaxMemoryCapacityGb", "INTEGER"),
            ("StorageCapacityGb", "INTEGER"),
            ("PowerDrawWatts", "INTEGER"),
            ("RatedPowerWatts", "INTEGER"),
            ("GpuLengthMm", "INTEGER"),
            ("MaxGpuLengthMm", "INTEGER"),
            ("CoolerHeightMm", "INTEGER"),
            ("MaxCoolerHeightMm", "INTEGER"),
            ("SupportedMotherboardFormFactors", "TEXT"),
            ("SupportedSockets", "TEXT"),
            ("SupportedStorageInterfaces", "TEXT"),
        ];
        foreach (var column in columns)
        {
            if (existing.Contains(column.Name))
                continue;

            command.CommandText = $"ALTER TABLE Components ADD COLUMN {column.Name} {column.Type};";
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    public IReadOnlyList<Component> GetAll()
    {
        var components = new List<Component>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Category, PriceKopecks,
                   Socket, MemoryType, MotherboardFormFactor, StorageInterface, PerformanceScore, MemoryCapacityGb, MaxMemoryCapacityGb, StorageCapacityGb,
                   PowerDrawWatts, RatedPowerWatts, GpuLengthMm, MaxGpuLengthMm, CoolerHeightMm, MaxCoolerHeightMm, SupportedMotherboardFormFactors, SupportedSockets, SupportedStorageInterfaces
            FROM Components ORDER BY Id;
            """;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            components.Add(new Component
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Category = Enum.Parse<ComponentCategory>(reader.GetString(2)),
                Price = reader.GetInt64(3) / 100m,
                Socket = reader.IsDBNull(4) ? null : reader.GetString(4),
                MemoryType = reader.IsDBNull(5) ? null : reader.GetString(5),
                MotherboardFormFactor = reader.IsDBNull(6) ? null : reader.GetString(6),
                StorageInterface = reader.IsDBNull(7) ? null : reader.GetString(7),
                PerformanceScore = reader.IsDBNull(8) ? null : reader.GetInt32(8),
                MemoryCapacityGb = reader.IsDBNull(9) ? null : reader.GetInt32(9),
                MaxMemoryCapacityGb = reader.IsDBNull(10) ? null : reader.GetInt32(10),
                StorageCapacityGb = reader.IsDBNull(11) ? null : reader.GetInt32(11),
                PowerDrawWatts = reader.IsDBNull(12) ? null : reader.GetInt32(12),
                RatedPowerWatts = reader.IsDBNull(13) ? null : reader.GetInt32(13),
                GpuLengthMm = reader.IsDBNull(14) ? null : reader.GetInt32(14),
                MaxGpuLengthMm = reader.IsDBNull(15) ? null : reader.GetInt32(15),
                CoolerHeightMm = reader.IsDBNull(16) ? null : reader.GetInt32(16),
                MaxCoolerHeightMm = reader.IsDBNull(17) ? null : reader.GetInt32(17),
                SupportedMotherboardFormFactors = ReadArray(reader, 18),
                SupportedSockets = ReadArray(reader, 19),
                SupportedStorageInterfaces = ReadArray(reader, 20),
            });
        }
        return components;
    }

    public void AddComponent(Component component)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        Insert(connection, null, component);
    }

    public void SeedDemoCatalog(IEnumerable<Component> components)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Components);";

        if ((long)command.ExecuteScalar()! == 0)
        {
            foreach (var component in components)
                Insert(connection, transaction, component);
        }

        transaction.Commit();
    }

    private static void Insert(SqliteConnection connection, SqliteTransaction? transaction, Component component)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Components (Name, Category, PriceKopecks,
                Socket, MemoryType, MotherboardFormFactor, StorageInterface, PerformanceScore, MemoryCapacityGb, MaxMemoryCapacityGb, StorageCapacityGb,
                PowerDrawWatts, RatedPowerWatts, GpuLengthMm, MaxGpuLengthMm, CoolerHeightMm, MaxCoolerHeightMm, SupportedMotherboardFormFactors, SupportedSockets, SupportedStorageInterfaces)
            VALUES ($name, $category, $price,
                $Socket, $MemoryType, $MotherboardFormFactor, $StorageInterface, $PerformanceScore, $MemoryCapacityGb, $MaxMemoryCapacityGb, $StorageCapacityGb,
                $PowerDrawWatts, $RatedPowerWatts, $GpuLengthMm, $MaxGpuLengthMm, $CoolerHeightMm, $MaxCoolerHeightMm, $SupportedMotherboardFormFactors, $SupportedSockets, $SupportedStorageInterfaces);
            """;
        command.Parameters.AddWithValue("$name", component.Name);
        command.Parameters.AddWithValue("$category", component.Category.ToString());
        command.Parameters.AddWithValue("$price", decimal.ToInt64(decimal.Round(component.Price * 100m, 0, MidpointRounding.AwayFromZero)));
        command.Parameters.AddWithValue("$Socket", (object?)component.Socket ?? DBNull.Value);
        command.Parameters.AddWithValue("$MemoryType", (object?)component.MemoryType ?? DBNull.Value);
        command.Parameters.AddWithValue("$MotherboardFormFactor", (object?)component.MotherboardFormFactor ?? DBNull.Value);
        command.Parameters.AddWithValue("$StorageInterface", (object?)component.StorageInterface ?? DBNull.Value);
        command.Parameters.AddWithValue("$PerformanceScore", (object?)component.PerformanceScore ?? DBNull.Value);
        command.Parameters.AddWithValue("$MemoryCapacityGb", (object?)component.MemoryCapacityGb ?? DBNull.Value);
        command.Parameters.AddWithValue("$MaxMemoryCapacityGb", (object?)component.MaxMemoryCapacityGb ?? DBNull.Value);
        command.Parameters.AddWithValue("$StorageCapacityGb", (object?)component.StorageCapacityGb ?? DBNull.Value);
        command.Parameters.AddWithValue("$PowerDrawWatts", (object?)component.PowerDrawWatts ?? DBNull.Value);
        command.Parameters.AddWithValue("$RatedPowerWatts", (object?)component.RatedPowerWatts ?? DBNull.Value);
        command.Parameters.AddWithValue("$GpuLengthMm", (object?)component.GpuLengthMm ?? DBNull.Value);
        command.Parameters.AddWithValue("$MaxGpuLengthMm", (object?)component.MaxGpuLengthMm ?? DBNull.Value);
        command.Parameters.AddWithValue("$CoolerHeightMm", (object?)component.CoolerHeightMm ?? DBNull.Value);
        command.Parameters.AddWithValue("$MaxCoolerHeightMm", (object?)component.MaxCoolerHeightMm ?? DBNull.Value);
        command.Parameters.AddWithValue("$SupportedMotherboardFormFactors", JsonSerializer.Serialize(component.SupportedMotherboardFormFactors));
        command.Parameters.AddWithValue("$SupportedSockets", JsonSerializer.Serialize(component.SupportedSockets));
        command.Parameters.AddWithValue("$SupportedStorageInterfaces", JsonSerializer.Serialize(component.SupportedStorageInterfaces));
        command.ExecuteNonQuery();
    }

    private static string[] ReadArray(SqliteDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal)
            ? []
            : JsonSerializer.Deserialize<string[]>(reader.GetString(ordinal)) ?? [];
    }
}
