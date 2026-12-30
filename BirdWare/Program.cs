using BirdWare.Business;
using BirdWare.Domain;
using BirdWare.Domain.Cache;
using BirdWare.Domain.Interfaces;
using BirdWare.EF;
using BirdWare.EF.Geography;
using BirdWare.EF.Interfaces;
using BirdWare.Interfaces;
using BirdWare.Security;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Caching.Memory;
using System.Diagnostics.CodeAnalysis;

namespace BirdWare
{
    [ExcludeFromCodeCoverage]
    public class Program
    {
        private const int PermitLimit = 10;
        private const int QueueLimit = 30;

        static readonly string corsPolicyName = "CorsPolicy";

        private static readonly bool EnableMCP = bool.Parse(Environment.GetEnvironmentVariable("enableMCP") ?? "false");

        public static void Main(string[] args)
        {
            Env.Load();

            var builder = WebApplication.CreateBuilder(args);

            AddCors(builder);
            AddRateLimiter(builder);
            AddAuthentication(builder);
            AddServices(builder);
            if(EnableMCP)
            {
                AddMCP(builder);
            }

            var app = builder.Build();
            app.UseAuthorization();
            app.MapControllers();
            app.UseCors(corsPolicyName);
            if (EnableMCP)
            {
                app.MapMcp();
            }

            if (Directory.Exists("wwwroot"))
            {
                app.UseDefaultFiles();
                app.UseStaticFiles();
            }

            app.Run();
        }

        private static void AddServices(WebApplicationBuilder builder)
        {
            builder.Services.AddAuthorization();
            builder.Services.AddControllers();
                //.AddJsonOptions(options =>
                //options.JsonSerializerOptions.NumberHandling =
                //JsonNumberHandling.AllowNamedFloatingPointLiterals);

            builder.Services.AddDbContextFactory<BirdWareContext>
                (options =>
                {
                    options.UseSqlServer(Environment.GetEnvironmentVariable("BirdWareConn"),
                                x => x.UseNetTopologySuite());
                    //.LogTo(Console.WriteLine,
                    //       LogLevel.Information,
                    //       DbContextLoggerOptions.None);
                });

            builder.Services.AddSingleton<ITagMemoryCache, TagMemoryCache>();

            builder.Services.AddTransient<IMemoryCache, MemoryCache>();
            builder.Services.AddTransient<ITagHandler, TagHandler>();
            builder.Services.AddTransient<ISoegArtIkkeSetPaaTurHandler, SoegArtIkkeSetPaaTurHandler>();
            builder.Services.AddTransient<IAnkomtsDagHandler, AnkomtsDagHandler>();
            builder.Services.AddTransient<IFugleturAnalyseHandler, FugleturAnalyseHandler>();
            builder.Services.AddTransient<IHvorKanJegFindeHandler, HvorKanJegFindeHandler>();

            builder.Services.AddScoped<ITokenClaimsValidator, TokenClaimsValidator>();
            builder.Services.AddTransient<IPolygonFacade, PolygonFacade>();

            builder.Services.AddMemoryCache();
            builder.Services.RegisterEF();
            builder.Services.RegisterDomain();
        }

        private static void AddMCP(WebApplicationBuilder builder)
        {
            builder.Services
                .AddMcpServer()
                .WithHttpTransport()
                .WithToolsFromAssembly();
        }

        private static void AddAuthentication(WebApplicationBuilder builder)
        {
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>           
                JwtBearerOptionsConfigurator.GetJWTBearerOptions(options)
            );
        }

        private static void NewMethod()
        {

        }

        private static void AddCors(WebApplicationBuilder builder)
        {
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(name: corsPolicyName,
                        builder =>
                        {
                            builder.WithOrigins(["http://localhost:8080", "http://birdwareadm.home"])
                                    .AllowAnyHeader()
                                    .SetIsOriginAllowed((host) => true)
                                    .AllowCredentials()
                                    .AllowAnyMethod();
                        });
            });
        }

        private static void AddRateLimiter(WebApplicationBuilder builder)
        {
            builder.Services.AddRateLimiter(options =>
            {
                options.AddConcurrencyLimiter("global", limiterOptions =>
                {
                    limiterOptions.PermitLimit = PermitLimit;
                    limiterOptions.QueueLimit = QueueLimit;
                });
            });
        }
    }
}