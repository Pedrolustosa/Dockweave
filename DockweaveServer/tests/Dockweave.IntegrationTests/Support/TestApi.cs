using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Web;

namespace Dockweave.IntegrationTests.Support;

public static class TestApi
{
    public const string StrongPassword = "Strong#Pass1";

    public static async Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    public static async Task<string> LoginTokenAsync(this HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();
        return (await response.ReadJsonAsync()).GetProperty("token").GetString()!;
    }

    public static HttpClient WithToken(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public static async Task<HttpClient> CreateAuthenticatedClientAsync(this DockweaveFactory factory, string email, string password)
    {
        var anonymous = factory.CreateClient();
        var token = await anonymous.LoginTokenAsync(email, password);
        return factory.CreateClient().WithToken(token);
    }

    public static async Task<HttpResponseMessage> RegisterAsync(this HttpClient client, string email, string password = StrongPassword)
    {
        return await client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            password,
            displayName = "Test Person",
            dateOfBirth = "1990-05-20",
            phoneNumber = "+5511999998888",
            termsAccepted = true
        });
    }

    public static async Task ConfirmAsync(this DockweaveFactory factory, string email)
    {
        var message = factory.Emails.LastTo(email) ?? throw new InvalidOperationException($"No e-mail captured for {email}");
        var uri = new Uri(message.ActionUrl!);
        var query = HttpUtility.ParseQueryString(uri.Query);

        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/confirm-email", new
        {
            userId = query["userId"],
            token = query["token"]
        });
        response.EnsureSuccessStatusCode();
    }

    public static async Task<string> CreateConfirmedUserAsync(this DockweaveFactory factory)
    {
        var email = $"user-{Guid.NewGuid():N}@example.com";
        var client = factory.CreateClient();

        (await client.RegisterAsync(email)).EnsureSuccessStatusCode();
        await factory.ConfirmAsync(email);

        return email;
    }
}
