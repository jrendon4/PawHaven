using System.Security.Cryptography;
using System.Text;
using MySqlConnector;
using PawHaven.Models;

namespace PawHaven.Services;

public class SqlAuthRepository
{
    private readonly string _connectionString;

    public SqlAuthRepository(string? connectionString = null)
    {
        _connectionString = connectionString ?? DbConfig.ConnectionString;
        EnsureAdminSeeded();
    }

    public static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    private void EnsureAdminSeeded()
    {
        const string checkSql = "SELECT COUNT(1) FROM users WHERE Role = 'Admin'";
        const string insertSql = """
            INSERT INTO users (UserId, LastName, FirstName, Birthday, Gender, ContactNumber, Address, Email, PasswordHash, Role)
            VALUES (@UserId, @LastName, @FirstName, @Birthday, @Gender, @ContactNumber, @Address, @Email, @PasswordHash, 'Admin')
            """;

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        using (var checkCmd = new MySqlCommand(checkSql, conn))
        {
            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0) return;
        }

        using var cmd = new MySqlCommand(insertSql, conn);
        cmd.Parameters.AddWithValue("@UserId", "ADM001");
        cmd.Parameters.AddWithValue("@LastName", "Rendon");
        cmd.Parameters.AddWithValue("@FirstName", "Jean Xandra M.");
        cmd.Parameters.AddWithValue("@Birthday", "01/01/2005");
        cmd.Parameters.AddWithValue("@Gender", "Female");
        cmd.Parameters.AddWithValue("@ContactNumber", "0917-884-2026");
        cmd.Parameters.AddWithValue("@Address", "Tagum City, Davao del Norte");
        cmd.Parameters.AddWithValue("@Email", "admin@pawhaven.ph");
        cmd.Parameters.AddWithValue("@PasswordHash", HashPassword("pawhaven2026"));
        cmd.ExecuteNonQuery();
    }

    public bool RegisterAdopter(User newUser, out string error)
    {
        error = "";
        string email = newUser.Email.Trim();

        const string existsSql = "SELECT COUNT(1) FROM users WHERE LOWER(Email) = LOWER(@Email)";
        const string nextIdSql = """
            SELECT COALESCE(MAX(CAST(SUBSTRING(UserId, 4) AS UNSIGNED)), 0)
            FROM users WHERE UserId LIKE 'USR%'
            """;
        const string insertSql = """
            INSERT INTO users (UserId, LastName, FirstName, Birthday, Gender, ContactNumber, Address, Email, PasswordHash, Role)
            VALUES (@UserId, @LastName, @FirstName, @Birthday, @Gender, @ContactNumber, @Address, @Email, @PasswordHash, 'Adopter')
            """;

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        using (var existsCmd = new MySqlCommand(existsSql, conn))
        {
            existsCmd.Parameters.AddWithValue("@Email", email);
            if (Convert.ToInt32(existsCmd.ExecuteScalar()) > 0)
            {
                error = "That email address is already registered.";
                return false;
            }
        }

        int nextNum;
        using (var idCmd = new MySqlCommand(nextIdSql, conn))
        {
            nextNum = Convert.ToInt32(idCmd.ExecuteScalar()) + 1;
        }

        newUser.UserId = $"USR{nextNum:D3}";
        newUser.Email = email;
        newUser.Role = "Adopter";

        using var insertCmd = new MySqlCommand(insertSql, conn);
        insertCmd.Parameters.AddWithValue("@UserId", newUser.UserId);
        insertCmd.Parameters.AddWithValue("@LastName", newUser.LastName.Trim());
        insertCmd.Parameters.AddWithValue("@FirstName", newUser.FirstName.Trim());
        insertCmd.Parameters.AddWithValue("@Birthday", string.IsNullOrWhiteSpace(newUser.Birthday) ? "01/01/2000" : newUser.Birthday);
        insertCmd.Parameters.AddWithValue("@Gender", string.IsNullOrWhiteSpace(newUser.Gender) ? "Prefer not to say" : newUser.Gender);
        insertCmd.Parameters.AddWithValue("@ContactNumber", (object?)newUser.ContactNumber.Trim() ?? DBNull.Value);
        insertCmd.Parameters.AddWithValue("@Address", (object?)newUser.Address.Trim() ?? DBNull.Value);
        insertCmd.Parameters.AddWithValue("@Email", newUser.Email);
        insertCmd.Parameters.AddWithValue("@PasswordHash", HashPassword(newUser.Password));
        insertCmd.ExecuteNonQuery();

        return true;
    }

    public User? Login(string email, string password, string expectedRole, out string error)
    {
        error = "";
        const string sql = """
            SELECT UserId, LastName, FirstName, Birthday, Gender, ContactNumber, Address, Email, PasswordHash, Role
            FROM users
            WHERE LOWER(Email) = LOWER(@Email)
            """;

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", email.Trim());

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
        {
            error = "Invalid email address or password.";
            return null;
        }

        string storedHash = reader.GetString("PasswordHash");
        if (!string.Equals(storedHash, HashPassword(password), StringComparison.OrdinalIgnoreCase))
        {
            error = "Invalid email address or password.";
            return null;
        }

        string role = reader.GetString("Role");
        if (!role.Equals(expectedRole, StringComparison.OrdinalIgnoreCase))
        {
            error = $"Access denied. This account is registered as {role}, not {expectedRole}.";
            return null;
        }

        return new User
        {
            UserId = reader.GetString("UserId"),
            LastName = reader.GetString("LastName"),
            FirstName = reader.GetString("FirstName"),
            Birthday = reader.GetString("Birthday"),
            Gender = reader.GetString("Gender"),
            ContactNumber = reader["ContactNumber"] as string ?? "",
            Address = reader["Address"] as string ?? "",
            Email = reader.GetString("Email"),
            Password = "",
            Role = role
        };
    }

    public bool UpdateAdminProfile(string userId, string firstName, string lastName, string email, string contactNumber, out string error)
    {
        error = "";
        const string sql = """
            UPDATE users
            SET FirstName = @FirstName, LastName = @LastName, Email = @Email, ContactNumber = @ContactNumber
            WHERE UserId = @UserId
            """;
        try
        {
            using var conn = new MySqlConnection(_connectionString);
            conn.Open();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@FirstName", firstName.Trim());
            cmd.Parameters.AddWithValue("@LastName", lastName.Trim());
            cmd.Parameters.AddWithValue("@Email", email.Trim());
            cmd.Parameters.AddWithValue("@ContactNumber", contactNumber.Trim());
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    public bool ChangePassword(string userId, string currentPassword, string newPassword, out string error)
    {
        error = "";
        const string checkSql = "SELECT PasswordHash FROM users WHERE UserId = @UserId";
        const string updateSql = "UPDATE users SET PasswordHash = @NewHash WHERE UserId = @UserId";

        using var conn = new MySqlConnection(_connectionString);
        conn.Open();

        using (var checkCmd = new MySqlCommand(checkSql, conn))
        {
            checkCmd.Parameters.AddWithValue("@UserId", userId);
            string? stored = checkCmd.ExecuteScalar()?.ToString();
            if (stored == null || !stored.Equals(HashPassword(currentPassword), StringComparison.OrdinalIgnoreCase))
            {
                error = "Current password is incorrect.";
                return false;
            }
        }

        using var updateCmd = new MySqlCommand(updateSql, conn);
        updateCmd.Parameters.AddWithValue("@UserId", userId);
        updateCmd.Parameters.AddWithValue("@NewHash", HashPassword(newPassword));
        updateCmd.ExecuteNonQuery();
        return true;
    }
<<<<<<< HEAD
}
=======
}
>>>>>>> origin/main
