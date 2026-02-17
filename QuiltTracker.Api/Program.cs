using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NLog;
using NLog.Extensions.Logging;
using NLog.Web;
using QuiltTracker.Api.Middlewares;
using QuiltTracker.Data;
using QuiltTracker.Service.Services;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using QuitTracker.Service.Services;
using Swashbuckle.AspNetCore.Filters;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var config = new ConfigurationBuilder()
   .SetBasePath(System.IO.Directory.GetCurrentDirectory())
   .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
   .Build();

NLog.LogManager.Configuration = new NLogLoggingConfiguration(config.GetSection("NLog"));
var logger = LogManager.Setup()
                       .LoadConfigurationFromAppSettings()
                       .GetCurrentClassLogger();
//var logger = NLogBuilder.ConfigureNLog("nlog.config").GetCurrentClassLogger();
builder.WebHost.ConfigureKestrel(c =>
{
    c.AddServerHeader = false;
    //c.Limits.MaxConcurrentConnections = 2;
    c.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(15);
});
builder.Services.AddMiniProfiler(options =>
{
    options.RouteBasePath = "/profiler"; // /profiler/results-index
}).AddEntityFramework();
var services = builder.Services;
var configuration = builder.Configuration;

// Add services to the container.

services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});
services.AddCors(options => options.AddPolicy("AngularApplicationPolicy", policy =>
{
    policy.WithOrigins(
        "http://localhost:4200")
          .AllowAnyHeader()
          .AllowAnyMethod()
          .WithExposedHeaders("WWW-Authenticate", "Token-Expired", "Set-Authorization").SetPreflightMaxAge(TimeSpan.FromHours(2));
}));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo() { Title = "WebAPI", Version = "v1" });
    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme()
    {
        Description = "Standard bearer token authorization",
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });
    options.OperationFilter<SecurityRequirementsOperationFilter>();
    options.AddSecurityRequirement(new OpenApiSecurityRequirement()
    {
        {
            new OpenApiSecurityScheme()
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
services.AddDbContext<QTDBContext>(options =>
{
    options.UseLazyLoadingProxies().UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.EnableSensitiveDataLogging();
});
//
//builder.Services.AddIdentity<ApplicationIdentityUser, IdentityRole<int>>(options =>
//{
//    //    options.Password.RequiredLength = 8;
//    //    options.Password.RequireLowercase = true;
//    //    options.Password.RequireUppercase = true;
//    //    options.Password.RequireNonAlphanumeric = true;
//    //    options.Password.RequireDigit = true;
//    //    options.SignIn.RequireConfirmedAccount = false;
//    //    options.SignIn.RequireConfirmedEmail = false;
//    //    options.SignIn.RequireConfirmedPhoneNumber = false;
//})
//              .AddEntityFrameworkStores<QTDBContext>()
//              .AddDefaultTokenProviders();
services.AddDefaultIdentity<ApplicationIdentityUser>().AddRoles<IdentityRole<int>>().AddEntityFrameworkStores<QTDBContext>();
services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = TokenHelper.Issuer,
                ValidAudience = TokenHelper.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(TokenHelper.Secret)),

                // ADD THIS to recognize "role" claim from your JWT
                RoleClaimType = "role",
                NameClaimType = "unique_name" // matches your token claim

            };

        });
services.AddAuthorization();
services.AddHttpContextAccessor();
services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
services.AddScoped(typeof(BaseViewModel));
services.AddScoped<IUserAuthService, UserAuthService>();
services.AddScoped<IUserService, UserService>();
services.AddScoped<IInventoryService, InventoryService>();
services.AddScoped<ICustomerService, CustomerService>();
services.AddScoped<IGenericService, GenericService>();
services.AddScoped<IMailService, MailService>();
services.AddScoped<IHelpService, HelpService>();
services.AddScoped<IDistributionService, DistributionService>();
services.AddScoped<ICarrierService, CarrierService>();
services.AddScoped<IOrderService, OrderService>();
services.AddScoped<ILocationService, LocationService>();
services.AddScoped<IQuiltService, QuiltService>();
services.AddScoped<IPalletService, PalletService>();
services.AddScoped<IShipmentService, ShipmentService>();
services.AddScoped<IReportsService, ReportService>();
services.AddScoped<IQRCodeService, QRCodeService>();
services.AddScoped<IAzureBlobStorageService, AzureBlobStorageService>();
services.AddScoped<IQuiltMovementHistoryService, QuiltMovementHistoryService>();
services.AddScoped<IUserGuideService, UserGuideService>();
services.AddScoped<IFeedbackService, FeedbackService>();
services.AddScoped<IEpicoreSyncService, EpicoreSyncService>();
services.AddScoped<IDashboardService, DashboardService>();
services.AddScoped<IParameterValidatorService, ParameterValidatorService>();
services.AddScoped<IJiraService, JiraService>();
services.AddScoped<ICustGroupService, CustGroupService>();

services.Configure<MailSettings>(configuration.GetSection("MailSettings"));
services.Configure<AzureBlobSettings>(configuration.GetSection("AzureBlobSettings"));
services.Configure<FormOptions>(o =>
{
    o.ValueLengthLimit = int.MaxValue;
    o.MultipartBodyLengthLimit = int.MaxValue;
    o.MemoryBufferThreshold = int.MaxValue;
});
services.AddResponseCaching();
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(configuration.GetSection("IpRateLimiting"));
builder.Services.Configure<IpRateLimitPolicies>(configuration.GetSection("IpRateLimitPolicies"));
builder.Services.AddInMemoryRateLimiting();
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();

builder.Services.AddScoped<IRepairTypeService, RepairTypeService>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddHsts(option =>
{
    option.IncludeSubDomains = true;
    option.MaxAge = TimeSpan.FromHours(100);
    option.Preload = true;
});
logger.Debug("init main");

try
{
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
    builder.Host.UseNLog();
    builder.Services.AddResponseCaching();
    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationIdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var dbContext = scope.ServiceProvider.GetRequiredService<QTDBContext>();
        //dbContext.Database.Migrate();
        await SeedIdentityData.SeedAsync(roleManager, userManager, dbContext);
    }
    app.UseCookiePolicy(
            new CookiePolicyOptions
            {
                Secure = CookieSecurePolicy.Always,
                MinimumSameSitePolicy = SameSiteMode.None,
                HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.Always
            });
    
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseMiniProfiler();
        app.UseHttpsRedirection();
    }
    else
    {
        app.UseHsts();
    }


    app.UseCors("AngularApplicationPolicy");
    app.UseStaticFiles();
    app.UseIpRateLimiting();
    //app.UseStaticFiles(new StaticFileOptions()
    //{
    //    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"Resources")),
    //    RequestPath = new PathString("/Resources")
    //});
    app.UseStaticFiles(new StaticFileOptions()
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"QRImages")),
        RequestPath = new PathString("/QRImages")
    });
    
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<ExceptionMiddleware>();
    app.UseSlidingExpiration();
    //app.UseTrackLoginTimeMiddleware();
    app.MapControllers();
    app.UseResponseCaching();
    app.Use(async (context, next) =>
    {
        context.Response.GetTypedHeaders().CacheControl =
            new Microsoft.Net.Http.Headers.CacheControlHeaderValue()
            {
                NoStore = true,
                NoCache = true
            };
        await next(context);
    });

    logger.Debug("Application Started....");
    app.UseMiddleware<NLog.Web.NLogRequestPostedBodyMiddleware>(
            new NLog.Web.NLogRequestPostedBodyMiddlewareOptions());

    //app.UseMiddleware<InfoLoggerMiddleware>();
    app.Run();
}
catch (Exception exception)
{
    // NLog: catch setup errors
    logger.Error(exception, "Stopped program because of exception");
    throw;
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    NLog.LogManager.Shutdown();
}




