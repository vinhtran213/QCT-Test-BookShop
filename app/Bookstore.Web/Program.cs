
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using WebOptimizer;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add connection string
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                if (string.IsNullOrEmpty(connectionString))
                {
                    // Use the connection string from Web.config as fallback
                    connectionString = "Server=(localdb)\\MSSQLLocalDB;Initial Catalog=BookStoreClassic;MultipleActiveResultSets=true;Integrated Security=SSPI;";
                    // Add it to the configuration
                    builder.Services.Configure<ConnectionStringsOptions>(options =>
                    {
                        options.BookstoreDatabaseConnection = connectionString;
                    });
                }

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Configure MVC options here if needed
                        options.EnableEndpointRouting = true;
                    });

                // Add bundling services
                builder.Services.AddWebOptimizer(pipeline =>
                {
                    // Configure bundles here similar to BundleConfig.RegisterBundles
                });

                // Configure logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();

                // Add service configurations based on Web.config appSettings
                ConfigureServices(builder.Services, builder.Configuration);

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();
                // For bundling and minification (WebOptimizer removed as it's not available)

                app.UseRouting();

                app.UseAuthorization();

                // Register routes (similar to RouteConfig.RegisterRoutes)
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register area routes if needed
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Global error handling
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next(context);
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "An unhandled exception occurred");
                        throw;
                    }
                });

                app.Run();
            }

            private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
            {
                // Environment settings
                var environment = configuration["Environment"] ?? "Development";

                // Service configurations
                var authService = configuration["Services/Authentication"] ?? "local";
                var dbService = configuration["Services/Database"] ?? "local";
                var fileService = configuration["Services/FileService"] ?? "local";
                var imageValidationService = configuration["Services/ImageValidationService"] ?? "local";
                var loggingService = configuration["Services/LoggingService"] ?? "local";

                // Authentication settings
                if (authService == "aws")
                {
                    // AWS Cognito settings would be configured here
                    // These would be retrieved from configuration or AWS Systems Manager Parameter Store
                }

                // File service settings
                if (fileService == "aws")
                {
                    // AWS S3 and CloudFront settings would be configured here
                    // These would be retrieved from configuration or AWS Systems Manager Parameter Store
                }

                // Add additional service configurations as needed
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class ConnectionStringsOptions
        {
            public string BookstoreDatabaseConnection { get; set; }
        }
    }