using System;
using System.IO;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MunicipalServicesMvc.Services;

namespace MunicipalServicesMvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC + TempData via Session (prevents 400 errors from big cookies)
            builder.Services
                .AddControllersWithViews()
                .AddSessionStateTempDataProvider();


            // Session settings
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(20);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            // Events repository (NDJSON path)
            var eventsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MunicipalServicesMvc", "events.ndjson");
            Directory.CreateDirectory(Path.GetDirectoryName(eventsPath)!);
            builder.Services.AddSingleton(new EventsRepository(eventsPath));

            // Recommender needs session access
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<EventRecommender>();

            // Wire a singleton repository with a persisted NDJSON file
            var savePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "MunicipalServicesMvc", "issues.ndjson");
            Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);
            builder.Services.AddSingleton<IssueRepository>(_ => new IssueRepository(savePath));
            builder.Services.AddSingleton<ServiceStatusManager>();

            var app = builder.Build();

            // Pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            else
            {
                app.UseDeveloperExceptionPage();
            }

           // app.UseHttpsRedirection();
            app.UseStaticFiles();  // serve wwwroot (css/js/img/uploads)

            app.UseRouting();

            app.UseSession();      // must be BEFORE Authorization/Endpoints
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
