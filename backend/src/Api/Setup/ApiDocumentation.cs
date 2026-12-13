using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using MiniCrm.Api.Auth;
using MiniCrm.Domain.Auditing;
using MiniCrm.Domain.Clients;
using Scalar.AspNetCore;

namespace MiniCrm.Api.Setup;

public static class ApiDocumentation
{
    private const string CookieScheme = "SessionCookie";

    private static readonly Dictionary<string, string> SharedDescriptions = new()
    {
        [nameof(ClientStatus)] = "Stage of the relationship with a client.",
        [nameof(PhoneCountry)] = "Country that defines the phone number format.",
        [nameof(AuditAction)] = "Action recorded in the audit trail.",
        [nameof(IFormFile)] = "Content of the uploaded file.",
        [nameof(ProblemDetails)] = "Description of a failure, in the Problem Details format (RFC 9457).",
    };

    private static readonly Dictionary<string, string> ProblemDescriptions = new()
    {
        ["type"] = "Address that identifies the type of problem.",
        ["title"] = "Short description of the problem.",
        ["status"] = "HTTP status code.",
        ["detail"] = "Explanation of this occurrence of the problem.",
        ["instance"] = "Address that identifies this occurrence of the problem.",
    };

    public static IServiceCollection AddApiDocumentation(this IServiceCollection services) => services
        .ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
        })
        .AddOpenApi(options => options
            .AddDocumentTransformer(DescribeApi)
            .AddOperationTransformer(DescribeSecurity)
            .AddSchemaTransformer(DescribeProblemDetails));

    public static void MapApiDocumentation(this WebApplication app)
    {
        app.MapOpenApi().AllowAnonymous();
        app.MapScalarApiReference(options => options
            .WithTitle("Mini CRM API")
            .DisableDefaultFonts()
            .DisableAgent()
            .DisableMcp()
            .DisableTelemetry()
            .HideDeveloperTools()
            .HideClientButton()).AllowAnonymous();
    }

    private static Task DescribeApi(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken ct)
    {
        document.Info = new OpenApiInfo
        {
            Title = "Mini CRM API",
            Version = "v1",
            Description = "Manages clients and their documents. Use the sign-in endpoint first: "
                + "the browser keeps the session cookie and sends it with the next requests.",
        };

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[CookieScheme] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Cookie,
            Name = AuthCookie.Name(AuthCookie.IsSecure(context.ApplicationServices.GetRequiredService<IConfiguration>())),
            Description = "HttpOnly cookie created by the sign-in endpoint.",
        };

        DescribeSharedSchemas(document.Components.Schemas ?? new Dictionary<string, IOpenApiSchema>());

        return Task.CompletedTask;
    }

    private static void DescribeSharedSchemas(IDictionary<string, IOpenApiSchema> schemas)
    {
        foreach (var (name, description) in SharedDescriptions)
        {
            if (schemas.TryGetValue(name, out var schema))
                schema.Description = description;
        }

        foreach (var property in schemas.Values.SelectMany(s => s.Properties?.Values ?? []))
            property.Description ??= property.OneOf?.FirstOrDefault(option => option.Description is not null)?.Description;
    }

    private static Task DescribeSecurity(OpenApiOperation operation, OpenApiOperationTransformerContext context, CancellationToken ct)
    {
        operation.Responses ??= [];
        operation.Responses.TryAdd("429", new OpenApiResponse { Description = "Too many requests. Try again in a minute." });

        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
            return Task.CompletedTask;

        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "There is no valid session." });
        operation.Security =
        [
            new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference(CookieScheme, context.Document)] = [] },
        ];

        return Task.CompletedTask;
    }

    private static Task DescribeProblemDetails(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken ct)
    {
        if (context.JsonTypeInfo.Type != typeof(ProblemDetails) || schema.Properties is null)
            return Task.CompletedTask;

        foreach (var (name, text) in ProblemDescriptions)
        {
            if (schema.Properties.TryGetValue(name, out var property))
                property.Description = text;
        }

        schema.Properties["code"] = new OpenApiSchema
        {
            Type = JsonSchemaType.String | JsonSchemaType.Null,
            Description = "Stable code that identifies the failure, such as client.email.duplicate.",
        };
        schema.Properties["errors"] = new OpenApiSchema
        {
            Type = JsonSchemaType.Object | JsonSchemaType.Null,
            Description = "Messages by field, when the request is invalid.",
            AdditionalProperties = new OpenApiSchema
            {
                Type = JsonSchemaType.Array,
                Items = new OpenApiSchema { Type = JsonSchemaType.String },
            },
        };

        return Task.CompletedTask;
    }
}
