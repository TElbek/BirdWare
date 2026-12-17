using BirdWare.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace BirdWare.Security
{
    public static class JwtBearerOptionsConfigurator
    {
        public static void GetJWTBearerOptions(JwtBearerOptions options)
        {
            SetTokenValidationParameters(options);
            SubscribeToJwtBearerEvents(options);
        }

        private static void SubscribeToJwtBearerEvents(JwtBearerOptions options)
        {
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    context.Token = context.Request.Cookies["accessToken"];
                    return Task.CompletedTask;
                },
                OnTokenValidated = async context =>
                {
                    var validator = context.HttpContext.RequestServices
                        .GetRequiredService<ITokenClaimsValidator>();

                    if (context.Principal is null ||
                        !await validator.ValidateAsync(context.Principal, context.HttpContext.RequestAborted))
                    {
                        context.Fail("Required token claims are missing or invalid.");
                    }
                }
            };
        }

        private static void SetTokenValidationParameters(JwtBearerOptions options)
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = "birdware.dk",
                ValidAudience = "birdware.dk",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Environment.GetEnvironmentVariable("appSecret") ?? string.Empty))
            };
        }
    }
}