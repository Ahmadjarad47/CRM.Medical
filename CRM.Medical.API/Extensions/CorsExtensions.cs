namespace CRM.Medical.API.Extensions;

public static class CorsExtensions
{
    public const string FrontendPolicy = "Frontend";

    /// <summary>Lets the front ends listed in <c>Cors:AllowedOrigins</c> call the API; the local dev server by default.</summary>
    public static IServiceCollection AddFrontendCors(this IServiceCollection services, IConfiguration configuration)
    {
        var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() is { Length: > 0 } configured
            ? configured
            : ["http://localhost:5173"];

        return services.AddCors(options => options.AddPolicy(FrontendPolicy, policy => policy
            .WithOrigins(origins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()));
    }
}
