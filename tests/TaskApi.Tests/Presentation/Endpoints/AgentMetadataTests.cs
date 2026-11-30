using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskApi.Tests.Presentation.Endpoints;

public sealed class AgentMetadataTests
{
    [Fact]
    public async Task OpenApi_ExposesAgentMetadataForBankingOperations()
    {
        using var factory = new OpenBankingApiFactory();
        using var development = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using var client = development.CreateClient();
        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));
        var operations = document.RootElement.GetProperty("paths").EnumerateObject()
            .SelectMany(path => path.Value.EnumerateObject())
            .Where(method => method.Value.ValueKind == JsonValueKind.Object &&
                method.Value.TryGetProperty("operationId", out _))
            .ToDictionary(method => method.Value.GetProperty("operationId").GetString()!, method => method.Value);

        Verify(operations["ListAccounts"], "read-only", false, "accounts:read", "safe-read", 200, null);
        Verify(operations["GetAccount"], "read-only", false, "accounts:read", "safe-read", 200, null);
        Verify(operations["GetAccountBalance"], "read-only", false, "accounts:read", "safe-read", 200, null);
        Verify(operations["ListAccountTransactions"], "read-only", false, "accounts:read", "safe-read", 200, null);
        Verify(operations["CreateConsent"], "consent-write", true, "consents:write", "no-automatic-retry", 201, "GetConsent");
        Verify(operations["GetConsent"], "read-only", false, "consents:read", "safe-read", 200, null);
        Verify(operations["RevokeConsent"], "consent-write", true, "consents:write", "no-automatic-retry", 200, "GetConsent");
        Verify(operations["CreatePayment"], "financial-write", true, "payments:write", "no-automatic-retry", 201, "GetPayment");
        Verify(operations["GetPayment"], "read-only", false, "payments:read", "safe-read", 200, null);
    }

    private static void Verify(JsonElement operation, string effect, bool confirmation,
        string permission, string retry, int status, string? followUp)
    {
        Assert.False(string.IsNullOrWhiteSpace(operation.GetProperty("summary").GetString()));
        Assert.False(string.IsNullOrWhiteSpace(operation.GetProperty("description").GetString()));
        var metadata = operation.GetProperty("x-agent");
        Assert.Equal(effect, metadata.GetProperty("side-effect").GetString());
        Assert.Equal(confirmation, metadata.GetProperty("requires-confirmation").GetBoolean());
        Assert.Equal(permission, metadata.GetProperty("required-permission").GetString());
        Assert.Equal(retry, metadata.GetProperty("retry-policy").GetString());
        Assert.Equal(status, metadata.GetProperty("success-status").GetInt32());
        if (followUp is null)
            Assert.False(metadata.TryGetProperty("follow-up-operation", out _));
        else
            Assert.Equal(followUp, metadata.GetProperty("follow-up-operation").GetString());
    }
}
