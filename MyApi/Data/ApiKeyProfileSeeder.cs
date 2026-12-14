
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Npgsql;
using NpgsqlTypes;

namespace MyApi.Data;

public static class ApiKeyProfileSeeder
{
    public static async Task SeedAsync(
        string connectionString,
        string contentRoot,
        CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(
            contentRoot,
            "Data",
            "JsonBronData",
            "user.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                "Het bestand user.json bestaat niet.",
                filePath);
        }

        using var document = JsonDocument.Parse(
            await File.ReadAllTextAsync(filePath, cancellationToken));

        if (document.RootElement.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException(
                "user.json moet een lijst met profielen bevatten.");
        }

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(cancellationToken);

        var totalProfiles = 0;
        var totalPermissions = 0;

        foreach (var profile in document.RootElement.EnumerateArray())
        {
            var apiKey = profile.GetProperty("api_key").GetString()
                ?? throw new InvalidDataException("Een API-key ontbreekt.");

            var app = profile.GetProperty("app").GetString()
                ?? throw new InvalidDataException("Een profielnaam ontbreekt.");

            var apiKeyHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(apiKey)));

            int profileId;

            await using (var command = new NpgsqlCommand(
                """
                INSERT INTO api_key_profiles (app, api_key_hash, is_active)
                VALUES (@app, @api_key_hash, true)
                ON CONFLICT (app)
                DO UPDATE SET
                    api_key_hash = EXCLUDED.api_key_hash,
                    is_active = true
                RETURNING "Id";
                """,
                connection,
                transaction))
            {
                command.Parameters.AddWithValue("app", NpgsqlDbType.Text, app);
                command.Parameters.AddWithValue(
                    "api_key_hash",
                    NpgsqlDbType.Text,
                    apiKeyHash);

                profileId = (int)(await command.ExecuteScalarAsync(cancellationToken)
                    ?? throw new InvalidOperationException(
                        $"Profiel '{app}' kon niet worden opgeslagen."));
            }

            var endpointAccess = profile.GetProperty("endpoint_access");

            foreach (var endpoint in endpointAccess.EnumerateObject())
            {
                var permissions = endpoint.Value;

                await using var command = new NpgsqlCommand(
                    """
                    INSERT INTO api_key_permissions
                    (
                        api_key_profile_id,
                        endpoint,
                        can_get,
                        can_post,
                        can_put,
                        can_delete
                    )
                    VALUES
                    (
                        @profile_id,
                        @endpoint,
                        @can_get,
                        @can_post,
                        @can_put,
                        @can_delete
                    )
                    ON CONFLICT (api_key_profile_id, endpoint)
                    DO UPDATE SET
                        can_get = EXCLUDED.can_get,
                        can_post = EXCLUDED.can_post,
                        can_put = EXCLUDED.can_put,
                        can_delete = EXCLUDED.can_delete;
                    """,
                    connection,
                    transaction);

                command.Parameters.AddWithValue("profile_id", profileId);
                command.Parameters.AddWithValue("endpoint", endpoint.Name);
                command.Parameters.AddWithValue(
                    "can_get", permissions.GetProperty("get").GetBoolean());
                command.Parameters.AddWithValue(
                    "can_post", permissions.GetProperty("post").GetBoolean());
                command.Parameters.AddWithValue(
                    "can_put", permissions.GetProperty("put").GetBoolean());
                command.Parameters.AddWithValue(
                    "can_delete", permissions.GetProperty("delete").GetBoolean());

                await command.ExecuteNonQueryAsync(cancellationToken);
                totalPermissions++;
            }

            totalProfiles++;
            Console.WriteLine($"API-keyprofiel verwerkt: {app}");
        }

        await transaction.CommitAsync(cancellationToken);

        Console.WriteLine(
            $"API-keyprofielen geïmporteerd: {totalProfiles} profielen en {totalPermissions} rechten.");
    }
}
