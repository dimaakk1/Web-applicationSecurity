using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Web_applicationSecurity.Tests;

public sealed class JwtTests : IDisposable
{
    private readonly BankApiFactory _factory = new();

    private HttpClient CreateClient() => _factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        AllowAutoRedirect = false
    });

    [Fact(DisplayName = "J1 Login returns JWT with role claim; Bearer GET accounts -> 200")]
    public async Task LoginReturnsUsableJwt()
    {
        using var client = CreateClient();
        using var login = await client.PostAsJsonAsync("/api/auth/login",
            new { username = "admin", password = "Admin123!" });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("token").GetString()!;
        Assert.Equal(3, token.Split('.').Length);

        var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');
        payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');
        var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
        Assert.Contains("Admin", json);
        Assert.Contains("BankSecurityApi", json);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        using var accounts = await client.GetAsync("/api/BankAccounts");
        Assert.Equal(HttpStatusCode.OK, accounts.StatusCode);
    }

    [Fact(DisplayName = "J2 Login with wrong password -> 401")]
    public async Task WrongPasswordIsRejected()
    {
        using var client = CreateClient();
        using var login = await client.PostAsJsonAsync("/api/auth/login",
            new { username = "admin", password = "wrong" });
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact(DisplayName = "J3 Tampered JWT -> 401")]
    public async Task TamperedTokenIsRejected()
    {
        using var client = CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ4In0.invalid");
        using var accounts = await client.GetAsync("/api/BankAccounts");
        Assert.Equal(HttpStatusCode.Unauthorized, accounts.StatusCode);
    }

    private async Task<HttpClient> LoginAsync(string username, string password)
    {
        var client = CreateClient();
        using var login = await client.PostAsJsonAsync("/api/auth/login", new { username, password });
        var token = (await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact(DisplayName = "J4 Admin reads audit notes incl. denied 403 of user")]
    public async Task AdminReadsAuditIncludingDenied()
    {
        using var user = await LoginAsync("user", "User123!");
        using (var denied = await user.GetAsync("/api/BankAccounts/admin-only"))
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var admin = await LoginAsync("admin", "Admin123!");
        using var response = await admin.GetAsync("/api/Audit?username=user&statusCode=403");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var notes = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains(notes.EnumerateArray(),
            n => n.GetProperty("path").GetString() == "/api/BankAccounts/admin-only");
    }

    [Fact(DisplayName = "J5 User reads own audit (/me) -> 200, all audit -> 403")]
    public async Task UserSeesOnlyOwnAudit()
    {
        using var user = await LoginAsync("user", "User123!");
        using (var all = await user.GetAsync("/api/Audit"))
            Assert.Equal(HttpStatusCode.Forbidden, all.StatusCode);

        using var me = await user.GetAsync("/api/Audit/me");
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var notes = await me.Content.ReadFromJsonAsync<JsonElement>();
        Assert.NotEmpty(notes.EnumerateArray());
        Assert.All(notes.EnumerateArray(), n => Assert.Equal("user", n.GetProperty("username").GetString()));
    }

    public void Dispose() => _factory.Dispose();
}
