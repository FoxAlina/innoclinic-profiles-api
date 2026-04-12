using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace InnoclinicProfiles.Infrastructure.Extensions;

public static class JwtAuthServiceCollectionExtension
{
    public static IServiceCollection AddJwtAuth(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!)),
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JwtSettings:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["JwtSettings:Audience"],
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var rawToken = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                        if (String.IsNullOrEmpty(rawToken)) return;

                        var userRepo = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                        var userRolesRepo = context.HttpContext.RequestServices.GetRequiredService<IUserRoleRepository>();

                        var userId = Guid.Empty;
                        var tokenHandler = new JsonWebTokenHandler();
                        var readtoken = tokenHandler.ReadJsonWebToken(rawToken);
                        var claim = readtoken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);

                        if (claim != null && !Guid.TryParse(claim.Value, out userId))
                            userId = Guid.Empty;

                        var user = await userRepo.GetByIdAsync(userId);

                        if (user != null)
                        {
                            var currentUser = context.HttpContext.RequestServices.GetRequiredService<IUser>();
                            currentUser.Id = user.Id;
                            currentUser.Roles = (await userRolesRepo.GetAllRoleNamesByUserIdAsync(user.Id)).ToList();
                        }
                        else
                        {
                            context.Fail("User does not exist.");
                            context.Response.Redirect("/login");
                        }
                    }
                };

                options.RequireHttpsMetadata = true;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(configuration["JwtSettings:Secret"])),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

        serviceCollection.AddAuthorization();

        return serviceCollection;
    }
}
