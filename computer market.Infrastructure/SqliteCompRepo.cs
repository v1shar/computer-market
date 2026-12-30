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
            ("Manufacturer", "TEXT"),
            ("HasIntegratedGraphics", "INTEGER"),
            ("SingleCoreScore", "INTEGER"),
            ("MultiCoreScore", "INTEGER"),
            ("GamingScore", "INTEGER"),
            ("WorkloadScore", "INTEGER"), ("ImageBytes", "BLOB"), ("RecommendedPsuWatts", "INTEGER"),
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
                   PowerDrawWatts, RatedPowerWatts, GpuLengthMm, MaxGpuLengthMm, CoolerHeightMm, MaxCoolerHeightMm, SupportedMotherboardFormFactors, SupportedSockets, SupportedStorageInterfaces, Manufacturer, HasIntegratedGraphics, SingleCoreScore, MultiCoreScore, GamingScore, WorkloadScore, ImageBytes, RecommendedPsuWatts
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
                Manufacturer = reader.IsDBNull(21) ? null : reader.GetString(21),
                HasIntegratedGraphics = !reader.IsDBNull(22) && reader.GetBoolean(22),
                SingleCoreScore = reader.IsDBNull(23) ? null : reader.GetInt32(23),
                MultiCoreScore = reader.IsDBNull(24) ? null : reader.GetInt32(24),
                GamingScore = reader.IsDBNull(25) ? null : reader.GetInt32(25),
                WorkloadScore = reader.IsDBNull(26) ? null : reader.GetInt32(26),
                ImageBytes = reader.IsDBNull(27) ? null : (byte[])reader.GetValue(27),
                RecommendedPsuWatts = reader.IsDBNull(28) ? null : reader.GetInt32(28),
            });
        }
        return components;
    }

    public void AddComponent(Component component)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            SELECT EXISTS (
                SELECT 1 FROM Components
                WHERE Category = $category AND TRIM(Name) = $name COLLATE NOCASE
            );
            """;
        command.Parameters.AddWithValue("$name", component.Name.Trim());
        command.Parameters.AddWithValue("$category", component.Category.ToString());
        if (Convert.ToInt64(command.ExecuteScalar()) == 1)
            throw new InvalidOperationException("В этой категории уже есть товар с таким названием.");

        Insert(connection, transaction, component);
        transaction.Commit();
    }

    public void SeedDemoCatalog(IEnumerable<Component> components,
        IEnumerable<(string Name, ComponentCategory Category, byte[] Placeholder)> withoutPhotos)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "DELETE FROM Components WHERE Name = $name AND Category = $category;";
        foreach (var removed in ProductCatalog.RetiredProducts)
        {
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$name", removed.Name);
            command.Parameters.AddWithValue("$category", removed.Category.ToString());
            command.ExecuteNonQuery();
        }

        command.CommandText = """
            DELETE FROM Components
            WHERE Name = $name AND Category = $category
              AND (ImageBytes IS NULL OR ImageBytes = $placeholder);
            """;
        foreach (var removed in withoutPhotos)
        {
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$name", removed.Name);
            command.Parameters.AddWithValue("$category", removed.Category.ToString());
            command.Parameters.AddWithValue("$placeholder", removed.Placeholder);
            command.ExecuteNonQuery();
        }

        command.CommandText = """
            UPDATE Components SET
                PriceKopecks = COALESCE($catalogPrice, PriceKopecks),
                Manufacturer = COALESCE(Manufacturer, $Manufacturer),
                SupportedSockets = COALESCE($catalogSockets, SupportedSockets),
                HasIntegratedGraphics = COALESCE(HasIntegratedGraphics, $HasIntegratedGraphics),
                SingleCoreScore = COALESCE(SingleCoreScore, $SingleCoreScore),
                MultiCoreScore = COALESCE(MultiCoreScore, $MultiCoreScore),
                GamingScore = COALESCE($GamingScore, GamingScore),
                WorkloadScore = COALESCE($WorkloadScore, WorkloadScore), PerformanceScore = COALESCE($PerformanceScore, PerformanceScore), ImageBytes = COALESCE($ImageBytes, ImageBytes), RecommendedPsuWatts = COALESCE($RecommendedPsuWatts, RecommendedPsuWatts)
            WHERE Name = $name AND Category = $category;
            """;
        foreach (var component in components)
        {
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$name", component.Name);
            command.Parameters.AddWithValue("$category", component.Category.ToString());
            command.Parameters.AddWithValue("$catalogSockets", component.Category == ComponentCategory.CpuCooler
                ? (object)JsonSerializer.Serialize(component.SupportedSockets) : DBNull.Value);
            command.Parameters.AddWithValue("$catalogPrice", ProductCatalog.TryGetCatalogPrice(component.Name, out decimal price)
                ? (object)decimal.ToInt64(price * 100m) : DBNull.Value);
            command.Parameters.AddWithValue("$Manufacturer", (object?)component.Manufacturer ?? DBNull.Value);
            command.Parameters.AddWithValue("$HasIntegratedGraphics", (object?)component.HasIntegratedGraphics ?? DBNull.Value);
            command.Parameters.AddWithValue("$SingleCoreScore", (object?)component.SingleCoreScore ?? DBNull.Value);
            command.Parameters.AddWithValue("$MultiCoreScore", (object?)component.MultiCoreScore ?? DBNull.Value);
            command.Parameters.AddWithValue("$GamingScore", (object?)component.GamingScore ?? DBNull.Value);
            command.Parameters.AddWithValue("$PerformanceScore", (object?)component.PerformanceScore ?? DBNull.Value);
            command.Parameters.AddWithValue("$WorkloadScore", (object?)component.WorkloadScore ?? DBNull.Value);
            command.Parameters.AddWithValue("$ImageBytes", (object?)component.ImageBytes ?? DBNull.Value);
            command.Parameters.AddWithValue("$RecommendedPsuWatts", (object?)component.RecommendedPsuWatts ?? DBNull.Value);
            if (command.ExecuteNonQuery() == 0)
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
                PowerDrawWatts, RatedPowerWatts, GpuLengthMm, MaxGpuLengthMm, CoolerHeightMm, MaxCoolerHeightMm, SupportedMotherboardFormFactors, SupportedSockets, SupportedStorageInterfaces, Manufacturer, HasIntegratedGraphics, SingleCoreScore, MultiCoreScore, GamingScore, WorkloadScore, ImageBytes, RecommendedPsuWatts)
            VALUES ($name, $category, $price,
                $Socket, $MemoryType, $MotherboardFormFactor, $StorageInterface, $PerformanceScore, $MemoryCapacityGb, $MaxMemoryCapacityGb, $StorageCapacityGb,
                $PowerDrawWatts, $RatedPowerWatts, $GpuLengthMm, $MaxGpuLengthMm, $CoolerHeightMm, $MaxCoolerHeightMm, $SupportedMotherboardFormFactors, $SupportedSockets, $SupportedStorageInterfaces, $Manufacturer, $HasIntegratedGraphics, $SingleCoreScore, $MultiCoreScore, $GamingScore, $WorkloadScore, $ImageBytes, $RecommendedPsuWatts);
            """;
        command.Parameters.AddWithValue("$name", component.Name);
        command.Parameters.AddWithValue("$category", component.Category.ToString());
        command.Parameters.AddWithValue("$price", decimal.ToInt64(decimal.Round(component.Price * 100m, 0, MidpointRounding.AwayFromZero)));
        command.Parameters.AddWithValue("$Manufacturer", (object?)component.Manufacturer ?? DBNull.Value);
        command.Parameters.AddWithValue("$HasIntegratedGraphics", (object?)component.HasIntegratedGraphics ?? DBNull.Value);
        command.Parameters.AddWithValue("$SingleCoreScore", (object?)component.SingleCoreScore ?? DBNull.Value);
        command.Parameters.AddWithValue("$MultiCoreScore", (object?)component.MultiCoreScore ?? DBNull.Value);
        command.Parameters.AddWithValue("$GamingScore", (object?)component.GamingScore ?? DBNull.Value);
        command.Parameters.AddWithValue("$WorkloadScore", (object?)component.WorkloadScore ?? DBNull.Value);
        command.Parameters.AddWithValue("$ImageBytes", (object?)component.ImageBytes ?? DBNull.Value);
        command.Parameters.AddWithValue("$RecommendedPsuWatts", (object?)component.RecommendedPsuWatts ?? DBNull.Value);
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
