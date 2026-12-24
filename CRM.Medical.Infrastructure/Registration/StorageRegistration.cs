using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using CRM.Medical.Application.Common.Storage;
using CRM.Medical.Application.Configuration.S3;
using CRM.Medical.Infrastructure.Storage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace CRM.Medical.Infrastructure.Registration;

/// <summary>S3-compatible file storage.</summary>
internal static class StorageRegistration
{
    public static IServiceCollection AddStorage(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<S3StorageSettings>(configuration.GetSection(S3StorageSettings.SectionName));
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var o = sp.GetRequiredService<IOptions<S3StorageSettings>>().Value;
            var credentials = new BasicAWSCredentials(o.AccessKey, o.SecretKey);

            if (!string.IsNullOrWhiteSpace(o.ServiceUrl))
            {
                var cfg = new AmazonS3Config
                {
                    ServiceURL = o.ServiceUrl,
                    ForcePathStyle = o.ForcePathStyle
                };
                return new AmazonS3Client(credentials, cfg);
            }

            var regionName = string.IsNullOrWhiteSpace(o.Region) ? "us-east-1" : o.Region;
            return new AmazonS3Client(credentials, RegionEndpoint.GetBySystemName(regionName));
        });

        services.AddScoped<IObjectStorageService, S3ObjectStorageService>();
        services.AddScoped<IFileStorageService, FileStorageService>();

        return services;
    }
}
