using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.OData;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi;
using TichuCounter.Middleware;
using TichuCounter.Service;
using TichuCounter.Util;

namespace TichuCounter;

public class Startup
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public Startup(IConfiguration configuration, IWebHostEnvironment environment)
    {
        _configuration = configuration;
        _environment = environment;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // Controllers
        services.AddControllers(o =>
                {
                    o.Filters.Add<ErrorResponseExceptionFilter>();
                    o.Filters.Add<DbUpdateExceptionFilter>();
                }
            )
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
            .AddOData(ODataSetup.Action());

        // Data
        if (_environment.IsDevelopment() || _environment.IsStaging() || _environment.IsProduction())
        {
            CommonStartupHelpers.ConfigureDatabase(services, _configuration);
        }

        // Util
        services.AddScoped<IAuditNameProvider, AuditNameProvider>();
        services.AddSingleton(TimeProvider.System);

        // Services
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IPlayerService, PlayerService>();

        // Dev
        ConfigureSwagger(services);
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseRouting();

        if (_environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseODataRouteDebug();
        }

        app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/", () => "Tichu Counter");
                endpoints.MapControllers();
            }
        );

        app.UseSwagger();
        app.UseSwaggerUI();
    }

    private static void ConfigureSwagger(IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(
                    "v1",
                    new OpenApiInfo
                    {
                        Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(),
                        Title = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>()?.Title,
                        Description = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description,
                        Contact = new OpenApiContact
                        {
                            Name = "CervelatDev",
                            Email = "",
                        }
                    }
                );

                options.OperationFilter<ODataOperationFilter>();
            }
        );
    }
}
