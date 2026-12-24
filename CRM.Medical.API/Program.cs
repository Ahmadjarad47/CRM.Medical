using System.Text.Json.Serialization;
using CRM.Medical.API.Binding;
using CRM.Medical.API.Extensions;
using CRM.Medical.API.Filters;
using CRM.Medical.API.Middlewares;
using CRM.Medical.API.Services;
using CRM.Medical.Application;
using CRM.Medical.Application.Abstractions;
using CRM.Medical.Infrastructure;
using CRM.Medical.Infrastructure.Persistence;
using CRM.Medical.RealTime;
using Microsoft.AspNetCore.Http.Features;

const long maxRequestBytes = 12 * 1024 * 1024;

var builder = WebApplication.CreateBuilder(args);

// Local secrets; the file is ignored by git. The server gets its secrets from the deploy workflow.
if (builder.Environment.IsDevelopment())
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = maxRequestBytes;
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = maxRequestBytes;
});

builder.Services.AddApiErrors(builder.Environment);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserAccessor, HttpContextCurrentUserAccessor>();

builder.Services.AddApplication();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddCrmSwagger();
builder.Services.AddCrmMiddlewares(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCrmRealTimeChat();
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddControllers(options =>
    {
        options.Filters.Add<ApiEnvelopeResultFilter>();
        options.ModelBinderProviders.Insert(0, new UtcDateTimeModelBinderProvider());
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.Converters.Add(new UtcDateTimeJsonConverter());
    });

var app = builder.Build();

// Apply migrations before IHostedService seeding touches the database.
await app.Services.ApplyDatabaseMigrationsWithBaselineAsync(app.Logger);

app.UseCrmMiddlewares();
app.UseCrmErrorHandling();

app.UseApiStatusCodePages();

app.Logger.LogInformation(
    "Environment: {EnvironmentName}. URLs follow ASPNETCORE_URLS / launch profile (not hardcoded here).",
    app.Environment.EnvironmentName
);
app.UseCors(CorsExtensions.FrontendPolicy);

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "CRM Medical API v1");
    options.RoutePrefix = "swagger";
});

app.MapControllers();
app.MapCrmChatHubs();

app.Run();
