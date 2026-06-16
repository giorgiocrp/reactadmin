using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using ReactAdmin.Modules.Auth.Infrastructure.Data;
using ReactAdmin.Modules.Auth.Infrastructure.Data.Seeding;
using ReactAdmin.Modules.Auth.Infrastructure.Services;
using ReactAdmin.Shared.Abstractions;

namespace ReactAdmin.Modules.Auth;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<ActiveDirectoryOptions>(configuration.GetSection(ActiveDirectoryOptions.SectionName));

        services.AddDbContext<AuthDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        if (environment.IsDevelopment())
        {
            services.AddScoped<IActiveDirectoryService, MockActiveDirectoryService>();
        }
        else
        {
            services.AddScoped<IActiveDirectoryService, LdapActiveDirectoryService>();
        }

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IRolePermissionResolver, RolePermissionResolver>();

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration is missing.");

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Bearer";
                options.DefaultChallengeScheme = "Bearer";
            })
            .AddJwtBearer("Bearer", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            })
            .AddNegotiate("Negotiate", _ => { });

        services.AddAuthorizationBuilder()
            .AddPolicy("Permission:dashboard.view", policy => policy.RequireClaim("permission", "dashboard.view"))
            .AddPolicy("Permission:roles.read", policy => policy.RequireClaim("permission", "roles.read"))
            .AddPolicy("Permission:roles.write", policy => policy.RequireClaim("permission", "roles.write"))
            .AddPolicy("Permission:permissions.read", policy => policy.RequireClaim("permission", "permissions.read"))
            .AddPolicy("Permission:ad-mappings.read", policy => policy.RequireClaim("permission", "ad-mappings.read"))
            .AddPolicy("Permission:ad-mappings.write", policy => policy.RequireClaim("permission", "ad-mappings.write"));

        services.ScanEndpoints();

        return services;
    }

    public static async Task InitializeAuthModuleAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
        await dbContext.Database.MigrateAsync(cancellationToken);
        await AuthDataSeeder.SeedAsync(dbContext, cancellationToken);
    }

    public static IServiceCollection ScanEndpoints(this IServiceCollection services)
    {
        var endpointTypes = typeof(DependencyInjection).Assembly
            .GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IEndpoint).IsAssignableFrom(t));

        foreach (var endpointType in endpointTypes)
        {
            services.AddSingleton(typeof(IEndpoint), endpointType);
        }

        return services;
    }

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var endpoints = app.ServiceProvider.GetServices<IEndpoint>();
        foreach (var endpoint in endpoints)
        {
            endpoint.MapEndpoint(app);
        }

        return app;
    }
}
