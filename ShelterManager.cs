<<<<<<< HEAD
using MySqlConnector;
using PawHaven.Models;

namespace PawHaven.Services;

public class ShelterManager
{
    private readonly string _connStr;
    public bool AutoMarkAdopted { get; set; } = true;

    public ShelterManager(string? connectionString = null)
    {
        _connStr = connectionString ?? DbConfig.ConnectionString;
        EnsurePhotoColumn();
        EnsureAgeUnitColumn();
        EnsureAdopterUserUnique();
        EnsureAdoptionDuplicateGuard();
        SeedSampleDataIfEmpty();
    }

    private void EnsureAdopterUserUnique()
    {
        const string selectSql = """
            SELECT UserId, AdopterId
            FROM adopters
            WHERE UserId IS NOT NULL
            ORDER BY UserId, AdopterId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        var canonicalByUser = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var duplicatePairs = new List<(string Canonical, string Duplicate)>();
        using (var selectCmd = new MySqlCommand(selectSql, conn))
        using (var reader = selectCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                string userId = reader.GetString("UserId");
                string adopterId = reader.GetString("AdopterId");
                if (canonicalByUser.TryGetValue(userId, out string? canonical))
                {
                    duplicatePairs.Add((canonical, adopterId));
                }
                else
                {
                    canonicalByUser[userId] = adopterId;
                }
            }
        }

        foreach (var pair in duplicatePairs)
        {
            using var updateCmd = new MySqlCommand(
                "UPDATE adoptions SET AdopterId = @Canonical WHERE AdopterId = @Duplicate",
                conn);
            updateCmd.Parameters.AddWithValue("@Canonical", pair.Canonical);
            updateCmd.Parameters.AddWithValue("@Duplicate", pair.Duplicate);
            updateCmd.ExecuteNonQuery();
        }

        foreach (var pair in duplicatePairs)
        {
            using var deleteCmd = new MySqlCommand(
                "DELETE FROM adopters WHERE AdopterId = @AdopterId", conn);
            deleteCmd.Parameters.AddWithValue("@AdopterId", pair.Duplicate);
            deleteCmd.ExecuteNonQuery();
        }

        const string indexSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.STATISTICS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'adopters'
              AND INDEX_NAME = 'UQ_adopters_UserId'
            """;
        using var indexCheck = new MySqlCommand(indexSql, conn);
        if (Convert.ToInt32(indexCheck.ExecuteScalar()) == 0)
        {
            using var createIndex = new MySqlCommand(
                "ALTER TABLE adopters ADD CONSTRAINT UQ_adopters_UserId UNIQUE (UserId)", conn);
            createIndex.ExecuteNonQuery();
        }
    }

    private void EnsureAdoptionDuplicateGuard()
    {
        const string selectSql = """
            SELECT ad.AdoptionId, ap.UserId, ad.AnimalId
            FROM adoptions ad
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            WHERE ap.UserId IS NOT NULL
            ORDER BY ap.UserId, ad.AnimalId, ad.AdoptionDate, ad.AdoptionId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        var duplicateIds = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var selectCmd = new MySqlCommand(selectSql, conn))
        using (var reader = selectCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                string key = $"{reader.GetString("UserId")}\u001f{reader.GetString("AnimalId")}";
                if (!seen.Add(key))
                    duplicateIds.Add(reader.GetString("AdoptionId"));
            }
        }

        foreach (string adoptionId in duplicateIds)
        {
            using var deleteCmd = new MySqlCommand(
                "DELETE FROM adoptions WHERE AdoptionId = @AdoptionId", conn);
            deleteCmd.Parameters.AddWithValue("@AdoptionId", adoptionId);
            deleteCmd.ExecuteNonQuery();
        }

        EnsureTrigger(conn, "adoption_unique_user_pet_insert", """
            CREATE TRIGGER adoption_unique_user_pet_insert
            BEFORE INSERT ON adoptions
            FOR EACH ROW
            BEGIN
                DECLARE duplicate_count INT;
                SELECT COUNT(*)
                INTO duplicate_count
                FROM adoptions ad
                INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
                WHERE ap.UserId = (
                    SELECT UserId FROM adopters WHERE AdopterId = NEW.AdopterId
                )
                  AND ad.AnimalId = NEW.AnimalId;
                IF duplicate_count > 0 THEN
                    SIGNAL SQLSTATE '45000'
                    SET MESSAGE_TEXT = 'You have already submitted an adoption request for this pet.';
                END IF;
            END
            """);
    }

    private static void EnsureTrigger(MySqlConnection conn, string triggerName, string createSql)
    {
        const string checkSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.TRIGGERS
            WHERE TRIGGER_SCHEMA = DATABASE() AND TRIGGER_NAME = @TriggerName
            """;

        using var checkCmd = new MySqlCommand(checkSql, conn);
        checkCmd.Parameters.AddWithValue("@TriggerName", triggerName);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) return;

        using var createCmd = new MySqlCommand(createSql, conn);
        createCmd.ExecuteNonQuery();
    }

    private void EnsurePhotoColumn()
    {
        const string checkSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'animals'
              AND COLUMN_NAME = 'PhotoPath'
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        using var checkCmd = new MySqlCommand(checkSql, conn);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
        {
            using var alterCmd = new MySqlCommand("ALTER TABLE animals ADD COLUMN PhotoPath VARCHAR(500) NULL", conn);
            alterCmd.ExecuteNonQuery();
        }
    }

    private void EnsureAgeUnitColumn()
    {
        const string checkSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'animals'
              AND COLUMN_NAME = 'AgeUnit'
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        using var checkCmd = new MySqlCommand(checkSql, conn);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
        {
            using var alterCmd = new MySqlCommand("ALTER TABLE animals ADD COLUMN AgeUnit VARCHAR(10) NOT NULL DEFAULT 'Years'", conn);
            alterCmd.ExecuteNonQuery();
        }
    }

    public void SeedSampleDataIfEmpty()
    {
        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        using var countCmd = new MySqlCommand("SELECT COUNT(1) FROM animals", conn);
        if (Convert.ToInt32(countCmd.ExecuteScalar()) > 0) return;

        var samples = new List<Animal>
        {
            new Dog { AnimalId = "PH-001", Name = "Brownie", Breed = "Aspin (Philippine Native)", Age = 2, AgeUnit = "Years", Gender = "Male", Size = "Medium", Status = AnimalStatus.Available, HealthNotes = "Fully vaccinated (5-in-1 & Anti-Rabies), dewormed, friendly with kids.", DateAdmitted = new DateTime(2026, 10, 12) },
            new Cat { AnimalId = "PH-002", Name = "Mochi", Breed = "Puspin / Domestic Shorthair", Age = 1, AgeUnit = "Years", Gender = "Female", Color = "Orange Tabby", Status = AnimalStatus.Available, HealthNotes = "Dewormed, litter-trained, playful and affectionate.", DateAdmitted = new DateTime(2026, 10, 18) },
            new Dog { AnimalId = "PH-003", Name = "Buddy", Breed = "Golden Retriever Mix", Age = 3, AgeUnit = "Years", Gender = "Male", Size = "Large", Status = AnimalStatus.Available, HealthNotes = "Neutered, energetic, loves walking and playing fetch.", DateAdmitted = new DateTime(2026, 10, 25) },
            new Cat { AnimalId = "PH-004", Name = "Ginger", Breed = "Tabby Mix", Age = 1, AgeUnit = "Years", Gender = "Male", Color = "Orange Tabby", Status = AnimalStatus.UnderCare, HealthNotes = "Recovering from mild skin allergy; scheduled for final checkup.", DateAdmitted = new DateTime(2026, 11, 2) },
            new Dog { AnimalId = "PH-005", Name = "Kobe", Breed = "Beagle Mix", Age = 2, AgeUnit = "Years", Gender = "Male", Size = "Small", Status = AnimalStatus.Available, HealthNotes = "Vaccinated, microchipped, great for apartment or house.", DateAdmitted = new DateTime(2026, 11, 8) },
            new Cat { AnimalId = "PH-006", Name = "Luna", Breed = "Siamese Mix", Age = 2, AgeUnit = "Years", Gender = "Female", Color = "Cream & Seal Point", Status = AnimalStatus.Adopted, HealthNotes = "Spayed and vaccinated. Happily adopted by a Tagum City family.", DateAdmitted = new DateTime(2026, 11, 1) }
        };

        foreach (var a in samples)
        {
            InsertAnimalInternal(conn, a);
        }

        const string adpSql = """
            INSERT INTO adopters (AdopterId, FullName, ContactNumber, Address, HomeEnvironmentNotes)
            VALUES
            ('ADP-101', 'Maria Clara Santos', '0917-452-8891', 'Apokon, Tagum City, Davao del Norte', 'Indoor condo living; verified pet-friendly residence.'),
            ('ADP-102', 'Juan Miguel Reyes', '0928-310-7742', 'Magugpo Poblacion, Tagum City', 'Has a fenced backyard and prior experience caring for large dogs.')
            """;
        using (var cmd = new MySqlCommand(adpSql, conn)) cmd.ExecuteNonQuery();

        const string trxSql = """
            INSERT INTO adoptions (AdoptionId, AnimalId, AdopterId, AdoptionDate, Status, Notes)
            VALUES
            ('TRX-1001', 'PH-006', 'ADP-101', '2026-11-12', 'Completed', 'Completed home visit and signed adoption agreement.'),
            ('TRX-1002', 'PH-002', 'ADP-101', '2026-11-22', 'Approved', 'Indoor condo living; verified pet-friendly residence.'),
            ('TRX-1003', 'PH-003', 'ADP-102', '2026-11-26', 'Pending', 'Has a fenced backyard and prior experience caring for large dogs.')
            """;
        using (var cmd = new MySqlCommand(trxSql, conn)) cmd.ExecuteNonQuery();
    }

    public List<Animal> GetAllAnimals()
    {
        const string sql = "SELECT * FROM animals ORDER BY AnimalId";
        var list = new List<Animal>();
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapAnimal(r));
        return list;
    }

    public Animal? GetAnimalById(string id) =>
        GetAllAnimals().FirstOrDefault(a => a.AnimalId.Equals(id, StringComparison.OrdinalIgnoreCase));

    public void AddAnimal(Animal animal)
    {
        const string nextIdSql = """
            SELECT IFNULL(MAX(CAST(SUBSTRING(AnimalId, 4) AS UNSIGNED)), 0)
            FROM animals WHERE AnimalId LIKE 'PH-%'
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        int nextNum;
        using (var idCmd = new MySqlCommand(nextIdSql, conn))
            nextNum = Convert.ToInt32(idCmd.ExecuteScalar()) + 1;

        animal.AnimalId = $"PH-{nextNum:000}";
        InsertAnimalInternal(conn, animal);
    }

    private static void InsertAnimalInternal(MySqlConnection conn, Animal animal)
    {
        const string sql = """
            INSERT INTO animals (AnimalId, AnimalType, Name, Species, Breed, Age, AgeUnit, Gender, Status, HealthNotes, PhotoPath, DateAdmitted, DogSize, CatColor)
            VALUES (@AnimalId, @AnimalType, @Name, @Species, @Breed, @Age, @AgeUnit, @Gender, @Status, @HealthNotes, @PhotoPath, @DateAdmitted, @DogSize, @CatColor)
            """;

        string type = animal is Cat ? "Cat" : "Dog";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AnimalId", animal.AnimalId);
        cmd.Parameters.AddWithValue("@AnimalType", type);
        cmd.Parameters.AddWithValue("@Name", animal.Name);
        cmd.Parameters.AddWithValue("@Species", type);
        cmd.Parameters.AddWithValue("@Breed", animal.Breed);
        cmd.Parameters.AddWithValue("@Age", animal.Age);
        cmd.Parameters.AddWithValue("@AgeUnit", string.IsNullOrWhiteSpace(animal.AgeUnit) ? "Years" : animal.AgeUnit);
        cmd.Parameters.AddWithValue("@Gender", animal.Gender);
        cmd.Parameters.AddWithValue("@Status", animal.Status.ToString());
        cmd.Parameters.AddWithValue("@HealthNotes", animal.HealthNotes);
        cmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrWhiteSpace(animal.PhotoPath) ? DBNull.Value : animal.PhotoPath);
        cmd.Parameters.AddWithValue("@DateAdmitted", animal.DateAdmitted);
        cmd.Parameters.AddWithValue("@DogSize", animal is Dog d ? (object)d.Size : DBNull.Value);
        cmd.Parameters.AddWithValue("@CatColor", animal is Cat c ? (object)c.Color : DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void UpdateAnimal(Animal animal)
    {
        const string sql = """
            UPDATE animals SET
                Name = @Name,
                Breed = @Breed,
                Age = @Age,
                AgeUnit = @AgeUnit,
                Gender = @Gender,
                Status = @Status,
                HealthNotes = @HealthNotes,
                PhotoPath = @PhotoPath,
                DogSize = @DogSize,
                CatColor = @CatColor
            WHERE AnimalId = @AnimalId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AnimalId", animal.AnimalId);
        cmd.Parameters.AddWithValue("@Name", animal.Name);
        cmd.Parameters.AddWithValue("@Breed", animal.Breed);
        cmd.Parameters.AddWithValue("@Age", animal.Age);
        cmd.Parameters.AddWithValue("@AgeUnit", string.IsNullOrWhiteSpace(animal.AgeUnit) ? "Years" : animal.AgeUnit);
        cmd.Parameters.AddWithValue("@Gender", animal.Gender);
        cmd.Parameters.AddWithValue("@Status", animal.Status.ToString());
        cmd.Parameters.AddWithValue("@HealthNotes", animal.HealthNotes);
        cmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrWhiteSpace(animal.PhotoPath) ? DBNull.Value : animal.PhotoPath);
        cmd.Parameters.AddWithValue("@DogSize", animal is Dog d ? (object)d.Size : DBNull.Value);
        cmd.Parameters.AddWithValue("@CatColor", animal is Cat c ? (object)c.Color : DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAnimal(string animalId)
    {
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var delAdoptions = new MySqlCommand("DELETE FROM adoptions WHERE AnimalId = @Id", conn);
        delAdoptions.Parameters.AddWithValue("@Id", animalId);
        delAdoptions.ExecuteNonQuery();

        using var cmd = new MySqlCommand("DELETE FROM animals WHERE AnimalId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", animalId);
        cmd.ExecuteNonQuery();
    }

    public List<Animal> SearchAnimals(string keyword, string speciesFilter = "All", AnimalStatus? statusFilter = null)
    {
        keyword = (keyword ?? "").Trim();
        return GetAllAnimals()
            .Where(a => speciesFilter == "All" || a.GetAnimalType().Equals(speciesFilter, StringComparison.OrdinalIgnoreCase))
            .Where(a => statusFilter == null || a.Status == statusFilter)
            .Where(a => keyword.Length == 0
                || a.AnimalId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.Breed.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.DisplayInfo().Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public string SubmitAdoptionApplication(string animalId, Adopter adopter, string notes)
    {
        const string duplicateSql = """
            SELECT COUNT(1)
            FROM adoptions ad
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            WHERE ap.UserId = @UserId AND ad.AnimalId = @AnimalId
            """;
        const string nextAdpSql = """
            SELECT IFNULL(MAX(CAST(SUBSTRING(AdopterId, 5) AS UNSIGNED)), 100)
            FROM adopters WHERE AdopterId LIKE 'ADP-%'
            """;
        const string insAdpSql = """
            INSERT INTO adopters (AdopterId, UserId, FullName, ContactNumber, Address, HomeEnvironmentNotes)
            VALUES (@AdopterId, @UserId, @FullName, @ContactNumber, @Address, @Notes)
            """;
        const string nextTrxSql = """
            SELECT IFNULL(MAX(CAST(SUBSTRING(AdoptionId, 5) AS UNSIGNED)), 1000)
            FROM adoptions WHERE AdoptionId LIKE 'TRX-%'
            """;
        const string insTrxSql = """
            INSERT INTO adoptions (AdoptionId, AnimalId, AdopterId, AdoptionDate, Status, Notes)
            VALUES (@AdoptionId, @AnimalId, @AdopterId, @AdoptionDate, 'Pending', @Notes)
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            if (!string.IsNullOrWhiteSpace(adopter.UserId))
            {
                using var duplicateCmd = new MySqlCommand(duplicateSql, conn, tx);
                duplicateCmd.Parameters.AddWithValue("@UserId", adopter.UserId);
                duplicateCmd.Parameters.AddWithValue("@AnimalId", animalId);
                if (Convert.ToInt32(duplicateCmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "You have already submitted an adoption request for this pet.");
            }

            const string findAdpSql = """
                SELECT AdopterId
                FROM adopters
                WHERE UserId = @UserId
                LIMIT 1
                """;
            const string updateAdpSql = """
                UPDATE adopters
                SET FullName = @FullName,
                    ContactNumber = @ContactNumber,
                    Address = @Address,
                    HomeEnvironmentNotes = @Notes
                WHERE AdopterId = @AdopterId
                """;

            string? existingAdopterId = null;
            if (!string.IsNullOrWhiteSpace(adopter.UserId))
            {
                using var findCmd = new MySqlCommand(findAdpSql, conn, tx);
                findCmd.Parameters.AddWithValue("@UserId", adopter.UserId);
                existingAdopterId = findCmd.ExecuteScalar()?.ToString();
            }

            if (existingAdopterId != null)
            {
                adopter.AdopterId = existingAdopterId;
                using var updateCmd = new MySqlCommand(updateAdpSql, conn, tx);
                updateCmd.Parameters.AddWithValue("@AdopterId", existingAdopterId);
                updateCmd.Parameters.AddWithValue("@FullName", adopter.FullName.Trim());
                updateCmd.Parameters.AddWithValue("@ContactNumber", adopter.ContactNumber.Trim());
                updateCmd.Parameters.AddWithValue("@Address", adopter.Address.Trim());
                updateCmd.Parameters.AddWithValue("@Notes", notes.Trim());
                updateCmd.ExecuteNonQuery();
            }
            else
            {
                int nextAdp;
                using (var c = new MySqlCommand(nextAdpSql, conn, tx))
                    nextAdp = Convert.ToInt32(c.ExecuteScalar()) + 1;
                adopter.AdopterId = $"ADP-{nextAdp}";

                using (var c = new MySqlCommand(insAdpSql, conn, tx))
                {
                    c.Parameters.AddWithValue("@AdopterId", adopter.AdopterId);
                    c.Parameters.AddWithValue("@UserId", (object?)adopter.UserId ?? DBNull.Value);
                    c.Parameters.AddWithValue("@FullName", adopter.FullName.Trim());
                    c.Parameters.AddWithValue("@ContactNumber", adopter.ContactNumber.Trim());
                    c.Parameters.AddWithValue("@Address", adopter.Address.Trim());
                    c.Parameters.AddWithValue("@Notes", notes.Trim());
                    c.ExecuteNonQuery();
                }
            }

            int nextTrx;
            using (var c = new MySqlCommand(nextTrxSql, conn, tx))
                nextTrx = Convert.ToInt32(c.ExecuteScalar()) + 1;
            string trxId = $"TRX-{nextTrx}";

            using (var c = new MySqlCommand(insTrxSql, conn, tx))
            {
                c.Parameters.AddWithValue("@AdoptionId", trxId);
                c.Parameters.AddWithValue("@AnimalId", animalId);
                c.Parameters.AddWithValue("@AdopterId", adopter.AdopterId);
                c.Parameters.AddWithValue("@AdoptionDate", DateTime.Now);
                c.Parameters.AddWithValue("@Notes", notes.Trim());
                c.ExecuteNonQuery();
            }

            tx.Commit();
            return trxId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Adoption> GetAllAdoptions()
    {
        const string sql = """
            SELECT
                ad.AdoptionId, ad.AnimalId, ad.AdopterId, ap.UserId, ad.AdoptionDate, ad.Status, ad.Notes,
                an.Name AS AnimalName, an.AnimalType AS AnimalSpecies,
                ap.FullName AS AdopterName, ap.ContactNumber AS AdopterContact, ap.Address AS AdopterAddress
            FROM adoptions ad
            INNER JOIN animals an ON ad.AnimalId = an.AnimalId
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            ORDER BY ad.AdoptionDate DESC, ad.AdoptionId DESC
            """;

        var list = new List<Adoption>();
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            Enum.TryParse<AdoptionStatus>(r.GetString("Status"), out var status);
            list.Add(new Adoption
            {
                AdoptionId = r.GetString("AdoptionId"),
                AnimalId = r.GetString("AnimalId"),
                AdopterId = r.GetString("AdopterId"),
                UserId = r.IsDBNull(r.GetOrdinal("UserId")) ? null : r.GetString("UserId"),
                AdoptionDate = r.GetDateTime("AdoptionDate"),
                Status = status,
                Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? "" : r.GetString("Notes"),
                AnimalName = r.GetString("AnimalName"),
                AnimalSpecies = r.GetString("AnimalSpecies"),
                AdopterName = r.GetString("AdopterName"),
                AdopterContact = r.GetString("AdopterContact"),
                AdopterAddress = r.GetString("AdopterAddress")
            });
        }
        return list;
    }

    public bool HasAdoptionRequest(string userId, string animalId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM adoptions ad
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            WHERE ap.UserId = @UserId AND ad.AnimalId = @AnimalId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@AnimalId", animalId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void UpdateAdoptionStatus(string adoptionId, string animalId, AdoptionStatus newStatus)
    {
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            using (var cmd = new MySqlCommand("UPDATE adoptions SET Status = @Status WHERE AdoptionId = @Id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@Id", adoptionId);
                cmd.Parameters.AddWithValue("@Status", newStatus.ToString());
                cmd.ExecuteNonQuery();
            }

            if (AutoMarkAdopted && newStatus == AdoptionStatus.Completed)
            {
                using var cmd = new MySqlCommand("UPDATE animals SET Status = 'Adopted' WHERE AnimalId = @AnimalId", conn, tx);
                cmd.Parameters.AddWithValue("@AnimalId", animalId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Adopter> GetAllAdopters()
    {
        const string sql = """
            SELECT MIN(ap.AdopterId) AS AdopterId,
                   ap.UserId,
                   MIN(ap.FullName) AS FullName,
                   MIN(ap.ContactNumber) AS ContactNumber,
                   MIN(ap.Address) AS Address,
                   MIN(ap.HomeEnvironmentNotes) AS HomeEnvironmentNotes,
                   COUNT(DISTINCT ad.AdoptionId) AS AppCount
            FROM adopters ap
            LEFT JOIN adoptions ad ON ap.AdopterId = ad.AdopterId
            GROUP BY ap.UserId
            ORDER BY AdopterId DESC
            """;

        var list = new List<Adopter>();
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Adopter
            {
                AdopterId = r.GetString("AdopterId"),
                UserId = r.IsDBNull(r.GetOrdinal("UserId")) ? null : r.GetString("UserId"),
                FullName = r.GetString("FullName"),
                ContactNumber = r.GetString("ContactNumber"),
                Address = r.GetString("Address"),
                HomeEnvironmentNotes = r.IsDBNull(r.GetOrdinal("HomeEnvironmentNotes")) ? "" : r.GetString("HomeEnvironmentNotes"),
                ApplicationCount = Convert.ToInt32(r["AppCount"])
            });
        }
        return list;
    }

    private static Animal MapAnimal(MySqlDataReader r)
    {
        string type = r.GetString("AnimalType");
        Enum.TryParse<AnimalStatus>(r.GetString("Status"), out var status);

        Animal animal = type.Equals("Cat", StringComparison.OrdinalIgnoreCase)
            ? new Cat { Color = r.IsDBNull(r.GetOrdinal("CatColor")) ? "" : r.GetString("CatColor") }
            : new Dog { Size = r.IsDBNull(r.GetOrdinal("DogSize")) ? "" : r.GetString("DogSize") };

        int photoCol = r.GetOrdinal("PhotoPath");
        int ageUnitCol = r.GetOrdinal("AgeUnit");

        animal.AnimalId = r.GetString("AnimalId");
        animal.Name = r.GetString("Name");
        animal.Breed = r.GetString("Breed");
        animal.Age = r.GetInt32("Age");
        animal.AgeUnit = r.IsDBNull(ageUnitCol) ? "Years" : r.GetString(ageUnitCol);
        animal.Gender = r.GetString("Gender");
        animal.Status = status;
        animal.HealthNotes = r.IsDBNull(r.GetOrdinal("HealthNotes")) ? "" : r.GetString("HealthNotes");
        animal.PhotoPath = r.IsDBNull(photoCol) ? null : r.GetString(photoCol);
        animal.DateAdmitted = r.GetDateTime("DateAdmitted");
        return animal;
    }
=======
using MySqlConnector;
using PawHaven.Models;

namespace PawHaven.Services;

public class ShelterManager
{
    private readonly string _connStr;
    public bool AutoMarkAdopted { get; set; } = true;

    public ShelterManager(string? connectionString = null)
    {
        _connStr = connectionString ?? DbConfig.ConnectionString;
        EnsurePhotoColumn();
        EnsureAgeUnitColumn();
        EnsureAdopterUserUnique();
        EnsureAdoptionDuplicateGuard();
        SeedSampleDataIfEmpty();
    }

    private void EnsureAdopterUserUnique()
    {
        const string selectSql = """
            SELECT UserId, AdopterId
            FROM adopters
            WHERE UserId IS NOT NULL
            ORDER BY UserId, AdopterId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        var canonicalByUser = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var duplicatePairs = new List<(string Canonical, string Duplicate)>();
        using (var selectCmd = new MySqlCommand(selectSql, conn))
        using (var reader = selectCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                string userId = reader.GetString("UserId");
                string adopterId = reader.GetString("AdopterId");
                if (canonicalByUser.TryGetValue(userId, out string? canonical))
                {
                    duplicatePairs.Add((canonical, adopterId));
                }
                else
                {
                    canonicalByUser[userId] = adopterId;
                }
            }
        }

        foreach (var pair in duplicatePairs)
        {
            using var updateCmd = new MySqlCommand(
                "UPDATE adoptions SET AdopterId = @Canonical WHERE AdopterId = @Duplicate",
                conn);
            updateCmd.Parameters.AddWithValue("@Canonical", pair.Canonical);
            updateCmd.Parameters.AddWithValue("@Duplicate", pair.Duplicate);
            updateCmd.ExecuteNonQuery();
        }

        foreach (var pair in duplicatePairs)
        {
            using var deleteCmd = new MySqlCommand(
                "DELETE FROM adopters WHERE AdopterId = @AdopterId", conn);
            deleteCmd.Parameters.AddWithValue("@AdopterId", pair.Duplicate);
            deleteCmd.ExecuteNonQuery();
        }

        const string indexSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.STATISTICS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'adopters'
              AND INDEX_NAME = 'UQ_adopters_UserId'
            """;
        using var indexCheck = new MySqlCommand(indexSql, conn);
        if (Convert.ToInt32(indexCheck.ExecuteScalar()) == 0)
        {
            using var createIndex = new MySqlCommand(
                "ALTER TABLE adopters ADD CONSTRAINT UQ_adopters_UserId UNIQUE (UserId)", conn);
            createIndex.ExecuteNonQuery();
        }
    }

    private void EnsureAdoptionDuplicateGuard()
    {
        const string selectSql = """
            SELECT ad.AdoptionId, ap.UserId, ad.AnimalId
            FROM adoptions ad
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            WHERE ap.UserId IS NOT NULL
            ORDER BY ap.UserId, ad.AnimalId, ad.AdoptionDate, ad.AdoptionId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        var duplicateIds = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var selectCmd = new MySqlCommand(selectSql, conn))
        using (var reader = selectCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                string key = $"{reader.GetString("UserId")}\u001f{reader.GetString("AnimalId")}";
                if (!seen.Add(key))
                    duplicateIds.Add(reader.GetString("AdoptionId"));
            }
        }

        foreach (string adoptionId in duplicateIds)
        {
            using var deleteCmd = new MySqlCommand(
                "DELETE FROM adoptions WHERE AdoptionId = @AdoptionId", conn);
            deleteCmd.Parameters.AddWithValue("@AdoptionId", adoptionId);
            deleteCmd.ExecuteNonQuery();
        }

        EnsureTrigger(conn, "adoption_unique_user_pet_insert", """
            CREATE TRIGGER adoption_unique_user_pet_insert
            BEFORE INSERT ON adoptions
            FOR EACH ROW
            BEGIN
                DECLARE duplicate_count INT;
                SELECT COUNT(*)
                INTO duplicate_count
                FROM adoptions ad
                INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
                WHERE ap.UserId = (
                    SELECT UserId FROM adopters WHERE AdopterId = NEW.AdopterId
                )
                  AND ad.AnimalId = NEW.AnimalId;
                IF duplicate_count > 0 THEN
                    SIGNAL SQLSTATE '45000'
                    SET MESSAGE_TEXT = 'You have already submitted an adoption request for this pet.';
                END IF;
            END
            """);
    }

    private static void EnsureTrigger(MySqlConnection conn, string triggerName, string createSql)
    {
        const string checkSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.TRIGGERS
            WHERE TRIGGER_SCHEMA = DATABASE() AND TRIGGER_NAME = @TriggerName
            """;

        using var checkCmd = new MySqlCommand(checkSql, conn);
        checkCmd.Parameters.AddWithValue("@TriggerName", triggerName);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) return;

        using var createCmd = new MySqlCommand(createSql, conn);
        createCmd.ExecuteNonQuery();
    }

    private void EnsurePhotoColumn()
    {
        const string checkSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'animals'
              AND COLUMN_NAME = 'PhotoPath'
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        using var checkCmd = new MySqlCommand(checkSql, conn);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
        {
            using var alterCmd = new MySqlCommand("ALTER TABLE animals ADD COLUMN PhotoPath VARCHAR(500) NULL", conn);
            alterCmd.ExecuteNonQuery();
        }
    }

    private void EnsureAgeUnitColumn()
    {
        const string checkSql = """
            SELECT COUNT(*)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = DATABASE()
              AND TABLE_NAME = 'animals'
              AND COLUMN_NAME = 'AgeUnit'
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        using var checkCmd = new MySqlCommand(checkSql, conn);
        if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
        {
            using var alterCmd = new MySqlCommand("ALTER TABLE animals ADD COLUMN AgeUnit VARCHAR(10) NOT NULL DEFAULT 'Years'", conn);
            alterCmd.ExecuteNonQuery();
        }
    }

    public void SeedSampleDataIfEmpty()
    {
        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        using var countCmd = new MySqlCommand("SELECT COUNT(1) FROM animals", conn);
        if (Convert.ToInt32(countCmd.ExecuteScalar()) > 0) return;

        var samples = new List<Animal>
        {
            new Dog { AnimalId = "PH-001", Name = "Brownie", Breed = "Aspin (Philippine Native)", Age = 2, AgeUnit = "Years", Gender = "Male", Size = "Medium", Status = AnimalStatus.Available, HealthNotes = "Fully vaccinated (5-in-1 & Anti-Rabies), dewormed, friendly with kids.", DateAdmitted = new DateTime(2026, 10, 12) },
            new Cat { AnimalId = "PH-002", Name = "Mochi", Breed = "Puspin / Domestic Shorthair", Age = 1, AgeUnit = "Years", Gender = "Female", Color = "Orange Tabby", Status = AnimalStatus.Available, HealthNotes = "Dewormed, litter-trained, playful and affectionate.", DateAdmitted = new DateTime(2026, 10, 18) },
            new Dog { AnimalId = "PH-003", Name = "Buddy", Breed = "Golden Retriever Mix", Age = 3, AgeUnit = "Years", Gender = "Male", Size = "Large", Status = AnimalStatus.Available, HealthNotes = "Neutered, energetic, loves walking and playing fetch.", DateAdmitted = new DateTime(2026, 10, 25) },
            new Cat { AnimalId = "PH-004", Name = "Ginger", Breed = "Tabby Mix", Age = 1, AgeUnit = "Years", Gender = "Male", Color = "Orange Tabby", Status = AnimalStatus.UnderCare, HealthNotes = "Recovering from mild skin allergy; scheduled for final checkup.", DateAdmitted = new DateTime(2026, 11, 2) },
            new Dog { AnimalId = "PH-005", Name = "Kobe", Breed = "Beagle Mix", Age = 2, AgeUnit = "Years", Gender = "Male", Size = "Small", Status = AnimalStatus.Available, HealthNotes = "Vaccinated, microchipped, great for apartment or house.", DateAdmitted = new DateTime(2026, 11, 8) },
            new Cat { AnimalId = "PH-006", Name = "Luna", Breed = "Siamese Mix", Age = 2, AgeUnit = "Years", Gender = "Female", Color = "Cream & Seal Point", Status = AnimalStatus.Adopted, HealthNotes = "Spayed and vaccinated. Happily adopted by a Tagum City family.", DateAdmitted = new DateTime(2026, 11, 1) }
        };

        foreach (var a in samples)
        {
            InsertAnimalInternal(conn, a);
        }

        const string adpSql = """
            INSERT INTO adopters (AdopterId, FullName, ContactNumber, Address, HomeEnvironmentNotes)
            VALUES
            ('ADP-101', 'Maria Clara Santos', '0917-452-8891', 'Apokon, Tagum City, Davao del Norte', 'Indoor condo living; verified pet-friendly residence.'),
            ('ADP-102', 'Juan Miguel Reyes', '0928-310-7742', 'Magugpo Poblacion, Tagum City', 'Has a fenced backyard and prior experience caring for large dogs.')
            """;
        using (var cmd = new MySqlCommand(adpSql, conn)) cmd.ExecuteNonQuery();

        const string trxSql = """
            INSERT INTO adoptions (AdoptionId, AnimalId, AdopterId, AdoptionDate, Status, Notes)
            VALUES
            ('TRX-1001', 'PH-006', 'ADP-101', '2026-11-12', 'Completed', 'Completed home visit and signed adoption agreement.'),
            ('TRX-1002', 'PH-002', 'ADP-101', '2026-11-22', 'Approved', 'Indoor condo living; verified pet-friendly residence.'),
            ('TRX-1003', 'PH-003', 'ADP-102', '2026-11-26', 'Pending', 'Has a fenced backyard and prior experience caring for large dogs.')
            """;
        using (var cmd = new MySqlCommand(trxSql, conn)) cmd.ExecuteNonQuery();
    }

    public List<Animal> GetAllAnimals()
    {
        const string sql = "SELECT * FROM animals ORDER BY AnimalId";
        var list = new List<Animal>();
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(MapAnimal(r));
        return list;
    }

    public Animal? GetAnimalById(string id) =>
        GetAllAnimals().FirstOrDefault(a => a.AnimalId.Equals(id, StringComparison.OrdinalIgnoreCase));

    public void AddAnimal(Animal animal)
    {
        const string nextIdSql = """
            SELECT IFNULL(MAX(CAST(SUBSTRING(AnimalId, 4) AS UNSIGNED)), 0)
            FROM animals WHERE AnimalId LIKE 'PH-%'
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();

        int nextNum;
        using (var idCmd = new MySqlCommand(nextIdSql, conn))
            nextNum = Convert.ToInt32(idCmd.ExecuteScalar()) + 1;

        animal.AnimalId = $"PH-{nextNum:000}";
        InsertAnimalInternal(conn, animal);
    }

    private static void InsertAnimalInternal(MySqlConnection conn, Animal animal)
    {
        const string sql = """
            INSERT INTO animals (AnimalId, AnimalType, Name, Species, Breed, Age, AgeUnit, Gender, Status, HealthNotes, PhotoPath, DateAdmitted, DogSize, CatColor)
            VALUES (@AnimalId, @AnimalType, @Name, @Species, @Breed, @Age, @AgeUnit, @Gender, @Status, @HealthNotes, @PhotoPath, @DateAdmitted, @DogSize, @CatColor)
            """;

        string type = animal is Cat ? "Cat" : "Dog";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AnimalId", animal.AnimalId);
        cmd.Parameters.AddWithValue("@AnimalType", type);
        cmd.Parameters.AddWithValue("@Name", animal.Name);
        cmd.Parameters.AddWithValue("@Species", type);
        cmd.Parameters.AddWithValue("@Breed", animal.Breed);
        cmd.Parameters.AddWithValue("@Age", animal.Age);
        cmd.Parameters.AddWithValue("@AgeUnit", string.IsNullOrWhiteSpace(animal.AgeUnit) ? "Years" : animal.AgeUnit);
        cmd.Parameters.AddWithValue("@Gender", animal.Gender);
        cmd.Parameters.AddWithValue("@Status", animal.Status.ToString());
        cmd.Parameters.AddWithValue("@HealthNotes", animal.HealthNotes);
        cmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrWhiteSpace(animal.PhotoPath) ? DBNull.Value : animal.PhotoPath);
        cmd.Parameters.AddWithValue("@DateAdmitted", animal.DateAdmitted);
        cmd.Parameters.AddWithValue("@DogSize", animal is Dog d ? (object)d.Size : DBNull.Value);
        cmd.Parameters.AddWithValue("@CatColor", animal is Cat c ? (object)c.Color : DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void UpdateAnimal(Animal animal)
    {
        const string sql = """
            UPDATE animals SET
                Name = @Name,
                Breed = @Breed,
                Age = @Age,
                AgeUnit = @AgeUnit,
                Gender = @Gender,
                Status = @Status,
                HealthNotes = @HealthNotes,
                PhotoPath = @PhotoPath,
                DogSize = @DogSize,
                CatColor = @CatColor
            WHERE AnimalId = @AnimalId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AnimalId", animal.AnimalId);
        cmd.Parameters.AddWithValue("@Name", animal.Name);
        cmd.Parameters.AddWithValue("@Breed", animal.Breed);
        cmd.Parameters.AddWithValue("@Age", animal.Age);
        cmd.Parameters.AddWithValue("@AgeUnit", string.IsNullOrWhiteSpace(animal.AgeUnit) ? "Years" : animal.AgeUnit);
        cmd.Parameters.AddWithValue("@Gender", animal.Gender);
        cmd.Parameters.AddWithValue("@Status", animal.Status.ToString());
        cmd.Parameters.AddWithValue("@HealthNotes", animal.HealthNotes);
        cmd.Parameters.AddWithValue("@PhotoPath", string.IsNullOrWhiteSpace(animal.PhotoPath) ? DBNull.Value : animal.PhotoPath);
        cmd.Parameters.AddWithValue("@DogSize", animal is Dog d ? (object)d.Size : DBNull.Value);
        cmd.Parameters.AddWithValue("@CatColor", animal is Cat c ? (object)c.Color : DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAnimal(string animalId)
    {
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var delAdoptions = new MySqlCommand("DELETE FROM adoptions WHERE AnimalId = @Id", conn);
        delAdoptions.Parameters.AddWithValue("@Id", animalId);
        delAdoptions.ExecuteNonQuery();

        using var cmd = new MySqlCommand("DELETE FROM animals WHERE AnimalId = @Id", conn);
        cmd.Parameters.AddWithValue("@Id", animalId);
        cmd.ExecuteNonQuery();
    }

    public List<Animal> SearchAnimals(string keyword, string speciesFilter = "All", AnimalStatus? statusFilter = null)
    {
        keyword = (keyword ?? "").Trim();
        return GetAllAnimals()
            .Where(a => speciesFilter == "All" || a.GetAnimalType().Equals(speciesFilter, StringComparison.OrdinalIgnoreCase))
            .Where(a => statusFilter == null || a.Status == statusFilter)
            .Where(a => keyword.Length == 0
                || a.AnimalId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.Breed.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.DisplayInfo().Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public string SubmitAdoptionApplication(string animalId, Adopter adopter, string notes)
    {
        const string duplicateSql = """
            SELECT COUNT(1)
            FROM adoptions ad
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            WHERE ap.UserId = @UserId AND ad.AnimalId = @AnimalId
            """;
        const string nextAdpSql = """
            SELECT IFNULL(MAX(CAST(SUBSTRING(AdopterId, 5) AS UNSIGNED)), 100)
            FROM adopters WHERE AdopterId LIKE 'ADP-%'
            """;
        const string insAdpSql = """
            INSERT INTO adopters (AdopterId, UserId, FullName, ContactNumber, Address, HomeEnvironmentNotes)
            VALUES (@AdopterId, @UserId, @FullName, @ContactNumber, @Address, @Notes)
            """;
        const string nextTrxSql = """
            SELECT IFNULL(MAX(CAST(SUBSTRING(AdoptionId, 5) AS UNSIGNED)), 1000)
            FROM adoptions WHERE AdoptionId LIKE 'TRX-%'
            """;
        const string insTrxSql = """
            INSERT INTO adoptions (AdoptionId, AnimalId, AdopterId, AdoptionDate, Status, Notes)
            VALUES (@AdoptionId, @AnimalId, @AdopterId, @AdoptionDate, 'Pending', @Notes)
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            if (!string.IsNullOrWhiteSpace(adopter.UserId))
            {
                using var duplicateCmd = new MySqlCommand(duplicateSql, conn, tx);
                duplicateCmd.Parameters.AddWithValue("@UserId", adopter.UserId);
                duplicateCmd.Parameters.AddWithValue("@AnimalId", animalId);
                if (Convert.ToInt32(duplicateCmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "You have already submitted an adoption request for this pet.");
            }

            const string findAdpSql = """
                SELECT AdopterId
                FROM adopters
                WHERE UserId = @UserId
                LIMIT 1
                """;
            const string updateAdpSql = """
                UPDATE adopters
                SET FullName = @FullName,
                    ContactNumber = @ContactNumber,
                    Address = @Address,
                    HomeEnvironmentNotes = @Notes
                WHERE AdopterId = @AdopterId
                """;

            string? existingAdopterId = null;
            if (!string.IsNullOrWhiteSpace(adopter.UserId))
            {
                using var findCmd = new MySqlCommand(findAdpSql, conn, tx);
                findCmd.Parameters.AddWithValue("@UserId", adopter.UserId);
                existingAdopterId = findCmd.ExecuteScalar()?.ToString();
            }

            if (existingAdopterId != null)
            {
                adopter.AdopterId = existingAdopterId;
                using var updateCmd = new MySqlCommand(updateAdpSql, conn, tx);
                updateCmd.Parameters.AddWithValue("@AdopterId", existingAdopterId);
                updateCmd.Parameters.AddWithValue("@FullName", adopter.FullName.Trim());
                updateCmd.Parameters.AddWithValue("@ContactNumber", adopter.ContactNumber.Trim());
                updateCmd.Parameters.AddWithValue("@Address", adopter.Address.Trim());
                updateCmd.Parameters.AddWithValue("@Notes", notes.Trim());
                updateCmd.ExecuteNonQuery();
            }
            else
            {
                int nextAdp;
                using (var c = new MySqlCommand(nextAdpSql, conn, tx))
                    nextAdp = Convert.ToInt32(c.ExecuteScalar()) + 1;
                adopter.AdopterId = $"ADP-{nextAdp}";

                using (var c = new MySqlCommand(insAdpSql, conn, tx))
                {
                    c.Parameters.AddWithValue("@AdopterId", adopter.AdopterId);
                    c.Parameters.AddWithValue("@UserId", (object?)adopter.UserId ?? DBNull.Value);
                    c.Parameters.AddWithValue("@FullName", adopter.FullName.Trim());
                    c.Parameters.AddWithValue("@ContactNumber", adopter.ContactNumber.Trim());
                    c.Parameters.AddWithValue("@Address", adopter.Address.Trim());
                    c.Parameters.AddWithValue("@Notes", notes.Trim());
                    c.ExecuteNonQuery();
                }
            }

            int nextTrx;
            using (var c = new MySqlCommand(nextTrxSql, conn, tx))
                nextTrx = Convert.ToInt32(c.ExecuteScalar()) + 1;
            string trxId = $"TRX-{nextTrx}";

            using (var c = new MySqlCommand(insTrxSql, conn, tx))
            {
                c.Parameters.AddWithValue("@AdoptionId", trxId);
                c.Parameters.AddWithValue("@AnimalId", animalId);
                c.Parameters.AddWithValue("@AdopterId", adopter.AdopterId);
                c.Parameters.AddWithValue("@AdoptionDate", DateTime.Now);
                c.Parameters.AddWithValue("@Notes", notes.Trim());
                c.ExecuteNonQuery();
            }

            tx.Commit();
            return trxId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Adoption> GetAllAdoptions()
    {
        const string sql = """
            SELECT
                ad.AdoptionId, ad.AnimalId, ad.AdopterId, ap.UserId, ad.AdoptionDate, ad.Status, ad.Notes,
                an.Name AS AnimalName, an.AnimalType AS AnimalSpecies,
                ap.FullName AS AdopterName, ap.ContactNumber AS AdopterContact, ap.Address AS AdopterAddress
            FROM adoptions ad
            INNER JOIN animals an ON ad.AnimalId = an.AnimalId
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            ORDER BY ad.AdoptionDate DESC, ad.AdoptionId DESC
            """;

        var list = new List<Adoption>();
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            Enum.TryParse<AdoptionStatus>(r.GetString("Status"), out var status);
            list.Add(new Adoption
            {
                AdoptionId = r.GetString("AdoptionId"),
                AnimalId = r.GetString("AnimalId"),
                AdopterId = r.GetString("AdopterId"),
                UserId = r.IsDBNull(r.GetOrdinal("UserId")) ? null : r.GetString("UserId"),
                AdoptionDate = r.GetDateTime("AdoptionDate"),
                Status = status,
                Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? "" : r.GetString("Notes"),
                AnimalName = r.GetString("AnimalName"),
                AnimalSpecies = r.GetString("AnimalSpecies"),
                AdopterName = r.GetString("AdopterName"),
                AdopterContact = r.GetString("AdopterContact"),
                AdopterAddress = r.GetString("AdopterAddress")
            });
        }
        return list;
    }

    public bool HasAdoptionRequest(string userId, string animalId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM adoptions ad
            INNER JOIN adopters ap ON ad.AdopterId = ap.AdopterId
            WHERE ap.UserId = @UserId AND ad.AnimalId = @AnimalId
            """;

        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@AnimalId", animalId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void UpdateAdoptionStatus(string adoptionId, string animalId, AdoptionStatus newStatus)
    {
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            using (var cmd = new MySqlCommand("UPDATE adoptions SET Status = @Status WHERE AdoptionId = @Id", conn, tx))
            {
                cmd.Parameters.AddWithValue("@Id", adoptionId);
                cmd.Parameters.AddWithValue("@Status", newStatus.ToString());
                cmd.ExecuteNonQuery();
            }

            if (AutoMarkAdopted && newStatus == AdoptionStatus.Completed)
            {
                using var cmd = new MySqlCommand("UPDATE animals SET Status = 'Adopted' WHERE AnimalId = @AnimalId", conn, tx);
                cmd.Parameters.AddWithValue("@AnimalId", animalId);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Adopter> GetAllAdopters()
    {
        const string sql = """
            SELECT MIN(ap.AdopterId) AS AdopterId,
                   ap.UserId,
                   MIN(ap.FullName) AS FullName,
                   MIN(ap.ContactNumber) AS ContactNumber,
                   MIN(ap.Address) AS Address,
                   MIN(ap.HomeEnvironmentNotes) AS HomeEnvironmentNotes,
                   COUNT(DISTINCT ad.AdoptionId) AS AppCount
            FROM adopters ap
            LEFT JOIN adoptions ad ON ap.AdopterId = ad.AdopterId
            GROUP BY ap.UserId
            ORDER BY AdopterId DESC
            """;

        var list = new List<Adopter>();
        using var conn = new MySqlConnection(_connStr);
        conn.Open();
        using var cmd = new MySqlCommand(sql, conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Adopter
            {
                AdopterId = r.GetString("AdopterId"),
                UserId = r.IsDBNull(r.GetOrdinal("UserId")) ? null : r.GetString("UserId"),
                FullName = r.GetString("FullName"),
                ContactNumber = r.GetString("ContactNumber"),
                Address = r.GetString("Address"),
                HomeEnvironmentNotes = r.IsDBNull(r.GetOrdinal("HomeEnvironmentNotes")) ? "" : r.GetString("HomeEnvironmentNotes"),
                ApplicationCount = Convert.ToInt32(r["AppCount"])
            });
        }
        return list;
    }

    private static Animal MapAnimal(MySqlDataReader r)
    {
        string type = r.GetString("AnimalType");
        Enum.TryParse<AnimalStatus>(r.GetString("Status"), out var status);

        Animal animal = type.Equals("Cat", StringComparison.OrdinalIgnoreCase)
            ? new Cat { Color = r.IsDBNull(r.GetOrdinal("CatColor")) ? "" : r.GetString("CatColor") }
            : new Dog { Size = r.IsDBNull(r.GetOrdinal("DogSize")) ? "" : r.GetString("DogSize") };

        int photoCol = r.GetOrdinal("PhotoPath");
        int ageUnitCol = r.GetOrdinal("AgeUnit");

        animal.AnimalId = r.GetString("AnimalId");
        animal.Name = r.GetString("Name");
        animal.Breed = r.GetString("Breed");
        animal.Age = r.GetInt32("Age");
        animal.AgeUnit = r.IsDBNull(ageUnitCol) ? "Years" : r.GetString(ageUnitCol);
        animal.Gender = r.GetString("Gender");
        animal.Status = status;
        animal.HealthNotes = r.IsDBNull(r.GetOrdinal("HealthNotes")) ? "" : r.GetString("HealthNotes");
        animal.PhotoPath = r.IsDBNull(photoCol) ? null : r.GetString(photoCol);
        animal.DateAdmitted = r.GetDateTime("DateAdmitted");
        return animal;
    }
>>>>>>> origin/main
}