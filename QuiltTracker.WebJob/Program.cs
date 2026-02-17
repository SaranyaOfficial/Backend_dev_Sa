using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QuiltTracker.Data;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using QuitTracker.Service.Services;
namespace QuiltTracker.WebJob
{
    public class Program
    {
        private static QuiltMovementHistoryService _quiltMovementHistoryService;
        private static QTDBContext _appDbContext;
        public static async Task Main()
        {

            // string connectionString = Environment.GetEnvironmentVariable("ConnectionStrings:DefaultConnection");

            var builder = new HostBuilder();
            var configuration = new ConfigurationBuilder()
               .AddJsonFile("appsettings.json")
               .Build();
            builder.ConfigureWebJobs(b =>
            {
                b.AddTimers();
                b.AddAzureStorageCoreServices();
            });
            builder.ConfigureServices(services =>
            {
                var dbConnectionString = configuration.GetSection("ConnectionStrings")["DefaultConnection"];
                services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
                services.AddHttpContextAccessor();
                services.AddSingleton<IConfiguration>(configuration);
                // services.AddTransient<INotificationsService, NotificationsService>();
                services.AddTransient<IMailService, MailService>();
                services.AddTransient<IQuiltMovementHistoryService, QuiltMovementHistoryService>();
                services.AddTransient<IShipmentService, ShipmentService>();
                services.AddTransient<IReportsService, ReportService>();
                services.AddDbContext<QTDBContext>(options => options.UseSqlServer(dbConnectionString));
                services.AddIdentity<ApplicationIdentityUser, IdentityRole<int>>()
                    .AddEntityFrameworkStores<QTDBContext>()
                    .AddDefaultTokenProviders();
                services.AddScoped(typeof(BaseViewModel));
                services.AddAutoMapper(typeof(Program));
                services.AddHostedService<Function>();
            });
            var host = builder.Build();
            try
            {
                await host.RunAsync();
            }
            catch (HostingStopException)
            {
                Console.WriteLine($"Bye fuction at {DateTime.UtcNow.ToString()}");
                //Host terminated
            }
        }
    }
}