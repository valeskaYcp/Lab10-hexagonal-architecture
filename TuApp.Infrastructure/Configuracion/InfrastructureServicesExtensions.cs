namespace TuApp.Infrastructure.Configuracion;
/*
public static class InfrastructureServicesExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // DataBase Connection
        services.AddDbContext<DbContext>((serviceProvider, options) =>
        {
            var connectionString = configuration.GetConnectionString(name: "DefaultConnection");
            options.UseNpgsql(connectionString);
        });

        // Services Register
        services.AddTransient<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IUploadFileToAzureStorageService, UploadFileToAzureStorageService>();
        services.AddScoped<IActivityService, ActivityService>();

        return services;
    }
}*/