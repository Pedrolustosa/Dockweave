using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Dockweave.Application.Settings;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace Dockweave.API.Bootstrap;

public static class DevelopmentSecretsBootstrapper
{
    private static readonly string[] SeedPasswordKeys = ["Seed:Admin:Password", "Seed:User:Password"];

    public static void Ensure(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            return;
        }

        var userSecretsId = typeof(DevelopmentSecretsBootstrapper).Assembly.GetCustomAttribute<UserSecretsIdAttribute>()?.UserSecretsId;
        if (string.IsNullOrWhiteSpace(userSecretsId))
        {
            return;
        }

        var path = ResolveSecretsPath(userSecretsId);
        var secrets = Load(path);
        var changed = false;

        var jwt = builder.Configuration["Jwt:Secret"];
        if (string.IsNullOrWhiteSpace(jwt) || jwt.Length < JwtSettings.MinimumSecretLength)
        {
            var generated = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            secrets["Jwt:Secret"] = JsonSerializer.SerializeToElement(generated);
            builder.Configuration["Jwt:Secret"] = generated;
            changed = true;
        }

        foreach (var key in SeedPasswordKeys)
        {
            if (!string.IsNullOrWhiteSpace(builder.Configuration[key]))
            {
                continue;
            }

            var generated = GeneratePassword();
            secrets[key] = JsonSerializer.SerializeToElement(generated);
            builder.Configuration[key] = generated;
            changed = true;
        }

        if (changed)
        {
            Save(path, secrets);
        }
    }

    private static string ResolveSecretsPath(string userSecretsId)
    {
        var appData = Environment.GetEnvironmentVariable("APPDATA");
        var root = !string.IsNullOrEmpty(appData)
            ? Path.Combine(appData, "Microsoft", "UserSecrets", userSecretsId)
            : Path.Combine(
                Environment.GetEnvironmentVariable("HOME") ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                ".microsoft",
                "usersecrets",
                userSecretsId);

        return Path.Combine(root, "secrets.json");
    }

    private static Dictionary<string, JsonElement> Load(string path)
    {
        if (!File.Exists(path))
        {
            return new Dictionary<string, JsonElement>();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(File.ReadAllText(path))
                ?? new Dictionary<string, JsonElement>();
        }
        catch (JsonException)
        {
            return new Dictionary<string, JsonElement>();
        }
    }

    private static void Save(string path, Dictionary<string, JsonElement> secrets)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(secrets, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static string GeneratePassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnopqrstuvwxyz";
        const string digits = "23456789";
        const string all = upper + lower + digits;

        var chars = new List<char> { Pick(upper), Pick(lower), Pick(digits) };
        while (chars.Count < 20)
        {
            chars.Add(Pick(all));
        }

        var array = chars.ToArray();
        RandomNumberGenerator.Shuffle(array.AsSpan());
        return new string(array);
    }

    private static char Pick(string source)
    {
        return source[RandomNumberGenerator.GetInt32(source.Length)];
    }
}
