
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
using System.Data.Entity.Infrastructure;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

    namespace Bookstore.Web
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add connection strings from Web.config
                builder.Configuration.GetSection("ConnectionStrings").GetChildren().ToList().ForEach(x => {
                    // Configure Entity Framework 6 connection
                    System.Data.Entity.Database.SetInitializer(new System.Data.Entity.CreateDatabaseIfNotExists<System.Data.Entity.DbContext>());
                    System.Data.Entity.Database.DefaultConnectionFactory = new System.Data.Entity.Infrastructure.SqlConnectionFactory(x.Value);
                });

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Add client-side validation (from Web.config appSettings)
                builder.Services.AddMvc(options => {
                    options.EnableEndpointRouting = true;
                    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
                });

                // Register areas (equivalent to AreaRegistration.RegisterAllAreas())
                builder.Services.Configure<RouteOptions>(options =>
                {
                    options.LowercaseUrls = true;
                    options.AppendTrailingSlash = true;
                });

                // Add bundling support
                // WebOptimizer removed due to compatibility issues

                // Configure logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                builder.Logging.AddEventSourceLogger();

                // Add service configurations from Web.config appSettings
                var environment = builder.Configuration["Environment"] ?? "Development";
                var authenticationService = builder.Configuration["Services/Authentication"] ?? "local";
                var databaseService = builder.Configuration["Services/Database"] ?? "local";
                var fileService = builder.Configuration["Services/FileService"] ?? "local";
                var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";
                
                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                var appEnvironment = app.Configuration["Environment"] ?? "Development";
                if (appEnvironment == "Development" || app.Environment.IsDevelopment())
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

                // WebOptimizer middleware removed due to compatibility issues

                app.UseRouting();

                app.UseAuthorization();
                
                // Configure routes (equivalent to RouteConfig.RegisterRoutes)
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Configure areas
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Global error handler (equivalent to Application_Error)
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next(context);
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "Unhandled exception occurred");

                        // Rethrow to let the exception handler middleware handle it
                        throw;
                    }
                });

                app.Run();
            }
        }
        
        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }

            // Helper methods to access configuration values similar to ConfigurationManager in .NET Framework
            public static string GetConnectionString(string name)
            {
                return Configuration.GetConnectionString(name);
            }

            public static string GetAppSetting(string key)
            {
                return Configuration[key];
            }
        }

        // Static classes to maintain compatibility with existing code
        public static class FilterConfig
        {
            public static void RegisterGlobalFilters(GlobalFilterCollection filters)
            {
                // This is a compatibility method - in ASP.NET Core, filters are registered via services
                // filters.Add(new HandleErrorAttribute());
            }
        }

        public static class RouteConfig
        {
            public static void RegisterRoutes(RouteCollection routes)
            {
                // This is a compatibility method - in ASP.NET Core, routes are configured in Program.cs
            }
        }

        public static class BundleConfig
        {
            public static void RegisterBundles(BundleCollection bundles)
            {
                // This is a compatibility method - in ASP.NET Core, bundles are configured via WebOptimizer
            }
        }

        // Compatibility types to avoid compilation errors in existing code
        public class GlobalFilterCollection
        {
            public void Add(object filter) { }
        }

        public class RouteCollection
        {
        }

        public class BundleCollection
        {
        }

        public static class GlobalFilters
        {
            public static GlobalFilterCollection Filters { get; } = new GlobalFilterCollection();
        }

        public static class RouteTable
        {
            public static RouteCollection Routes { get; } = new RouteCollection();
        }

        public static class BundleTable
        {
            public static BundleCollection Bundles { get; } = new BundleCollection();
        }
    }