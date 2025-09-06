using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using System;
using NLog;
using Autofac;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Configure NLog
                var config = new NLog.Config.LoggingConfiguration();

                // Add console target for local debugging
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");

                // Set up rules
                config.AddRule(LogLevel.Debug, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Configure application settings
                // This is a placeholder for actual configuration code
                LogManager.GetCurrentClassLogger().Info("Configuration initialized");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Configure dependency injection with Autofac
                var builder = new ContainerBuilder();

                // Register your dependencies here
                // builder.RegisterType<YourService>().As<IYourService>();

                var container = builder.Build();

                // Set the dependency resolver
                // app.UseAutofacMiddleware(container);

                LogManager.GetCurrentClassLogger().Info("Dependency injection configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication
                // This is a placeholder for actual authentication configuration

                LogManager.GetCurrentClassLogger().Info("Authentication configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}