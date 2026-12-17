using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MonthlyReport.BLL.Extensions;
using MonthlyReport.BLL.Interfaces;
using MonthlyReport.BLL.Services;
using MonthlyReport.BLL.Services.Exporters;
using MonthlyReport.DAL;
using MonthlyReport.Server.Services;
using System.Text.Json.Serialization;

namespace MonthlyReport.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var services = builder.Services;

            var configuration = builder.Configuration;

            var environment = builder.Environment;

            await AddServices(services, environment);

            AddDatabase(services, configuration);

            AddIdentity(services);

            var app = builder.Build();

            await SeedDatabase(app);

            AddMiddlewares(app);

            app.MapControllers();

            app.MapRazorPages();

            app.MapFallbackToFile("/index.html");

            app.Run();
        }

        private static async Task SeedDatabase(WebApplication webApplication)
        {
            using var scope = webApplication.Services.CreateScope();

            var seeder = scope.ServiceProvider.GetRequiredService<MonthlyReportSeeder>();
            await seeder.MigrateAsync();

            if (webApplication.Environment.IsDevelopment() && webApplication.Configuration.GetValue<bool>("SeedSampleData"))
            {
                var email = webApplication.Configuration["SeedUser:Email"]
                    ?? throw new InvalidOperationException("SeedUser:Email must be configured to seed sample data.");
                var password = webApplication.Configuration["SeedUser:Password"]
                    ?? throw new InvalidOperationException("SeedUser:Password must be configured to seed sample data.");

                await seeder.SeedSampleDataAsync(email, password);
            }
        }

        private static void AddDatabase(IServiceCollection services, ConfigurationManager configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddNpgsql<MonthlyReportContext>(connectionString);
        }

        private static void AddIdentity(IServiceCollection services)
        {
            services
                .AddDefaultIdentity<IdentityUser>()
                .AddEntityFrameworkStores<MonthlyReportContext>();

            services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnRedirectToLogin = context =>
                {
                    if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = 401;
                    }
                    else
                    {
                        context.Response.Redirect(options.LoginPath);
                    }

                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    if (context.HttpContext.Request.Path.StartsWithSegments("/api"))
                    {
                        context.Response.StatusCode = 403;
                    }
                    else
                    {
                        context.Response.Redirect(options.AccessDeniedPath);
                    }

                    return Task.CompletedTask;
                };
            });
        }

        private static async Task AddServices(IServiceCollection services, IHostEnvironment hostEnvironment)
        {
            services
                .AddControllersWithViews()
                .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
                .AddDataAnnotationsLocalization();

            services.AddRazorPages();

            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen();

            await hostEnvironment.PreparePuppeteerAsync();

            services.AddScoped<MonthlyReportSeeder>();

            services.AddScoped<IEntryService, EntryService>();

            services.AddScoped<IExporterFactory, ExporterFactory>();

            services.AddScoped<IExportService, ExportService>();

            AddExporters(services);

            services.AddScoped<ITemplateService, RazorViewsTemplateService>();

            services.AddScoped<IHtmlToPdfConverter, HtmlToPdfConverter>();
        }

        private static void AddExporters(IServiceCollection services)
        {
            services.AddTransient<IExporter, XlsxExporter>();
            services.AddTransient<IExporter, XlsExporter>();
            services.AddTransient<IExporter, CsvExporter>();
            services.AddTransient<IExporter, PdfExporter>();
            services.AddTransient<IExporter, HtmlExporter>();
            services.AddTransient<IExporter, JsonExporter>();
            services.AddTransient<IExporter, XmlExporter>();
            services.AddTransient<IExporter, TxtExporter>();
        }

        private static void AddMiddlewares(WebApplication app)
        {
            app.UseDefaultFiles();

            app.UseStaticFiles();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
        }
    }
}
