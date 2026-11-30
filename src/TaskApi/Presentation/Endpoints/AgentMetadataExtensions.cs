using System.Text.Json.Nodes;
using Microsoft.OpenApi;

namespace TaskApi.Presentation.Endpoints;

internal static class AgentMetadataExtensions
{
    internal static RouteHandlerBuilder WithAgentMetadata(
        this RouteHandlerBuilder builder, string summary, string description,
        string sideEffect, bool requiresConfirmation, string requiredPermission,
        string retryPolicy, int successStatus, string? followUpOperation = null)
    {
        return builder.WithSummary(summary).WithDescription(description)
            .AddOpenApiOperationTransformer((operation, context, cancellationToken) =>
            {
                var metadata = new JsonObject
                {
                    ["side-effect"] = sideEffect,
                    ["requires-confirmation"] = requiresConfirmation,
                    ["required-permission"] = requiredPermission,
                    ["retry-policy"] = retryPolicy,
                    ["success-status"] = successStatus
                };
                if (followUpOperation is not null)
                    metadata["follow-up-operation"] = followUpOperation;

                operation.Extensions ??= new Dictionary<string, IOpenApiExtension>();
                operation.Extensions["x-agent"] = new JsonNodeExtension(metadata);
                return Task.CompletedTask;
            });
    }
}
