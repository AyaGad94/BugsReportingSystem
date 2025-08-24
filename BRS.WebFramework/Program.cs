using AutoMapper;
using BRS.BLL.Configurations;
using BRS.BLL.Interfaces;
using BRS.BLL.Profiles;
using BRS.BLL.Services.Auth;
using BRS.BLL.Services.Notifications;
using BRS.BLL.Services.Projects;
using BRS.BLL.Services.Stories;
using BRS.BLL.Services.Tasks;
using BRS.BLL.Services.Users;
using BRS.BLL.Services.Bugs;
using BRS.BLL.Services;
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.UnitOfWork;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Repositories.Bugs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Net.WebSockets;

namespace BRS.WebFramework
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Load configuration
            builder.Configuration
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
                .AddEnvironmentVariables();

            // SQL
            builder.Services.AddDbContext<BRSDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllers();

            // ✅ CORS: allow frontend domains
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins(
                     "http://localhost:3000",
                     "http://localhost:4200",
                  "http://127.0.0.1:5500",
                 "http://bds44.runasp.net"
                       )
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

            // JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:SecretKey"] 
                            ?? throw new InvalidOperationException("JWT Secret Key is not configured"))
                        ),
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ValidateTokenReplay = true
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var tokenBlacklistService = context.HttpContext.RequestServices.GetRequiredService<ITokenBlacklistService>();
                        var token = context.SecurityToken as JwtSecurityToken;
                        var tokenString = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

                        if (tokenBlacklistService.IsBlacklisted(tokenString))
                        {
                            context.Fail("Token has been revoked");
                        }

                        return Task.CompletedTask;
                    }
                };
            });

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Bugs Reporting System API",
                    Version = "v1",
                    Description = "API for the Bug Reporting System",
                    Contact = new OpenApiContact
                    {
                        Name = "Your Team",
                        Email = "aya.r.gad.94@gmail.com"
                    }
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer {token}'.",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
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

            // AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(TaskProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(StoryProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectMemberProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectStatusProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugAttachmentProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugProfile).Assembly);

            // Unit of Work & Repositories
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IBugRepository, BugRepository>();

            // Services
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
            builder.Services.AddScoped<IProjectMemberService, ProjectMemberService>();
            builder.Services.AddScoped<IStoryService, StoryService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<ITaskService, TaskService>();
            builder.Services.AddScoped<IBugHistoryService, BugHistoryService>();
            builder.Services.AddScoped<IBugAttachmentService, BugAttachmentService>();

            builder.Services.AddScoped<IBugService>(sp =>
                new BugService(
                    sp.GetRequiredService<IUnitOfWork>(),
                    sp.GetRequiredService<IMapper>()
                )
            );

            builder.Services.AddSingleton<ITokenBlacklistService, TokenBlacklistService>();
            builder.Services.AddHostedService<RefreshTokenCleanupService>();

            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

            var app = builder.Build();

            // ✅ Use CORS
            app.UseCors("AllowFrontend");

            // Swagger
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "BRS API v1");
            });


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // show full error
}
else
{
    app.UseExceptionHandler("/error");
}




            app.UseHttpsRedirection();

            // WebSockets
            var webSocketOptions = new WebSocketOptions
            {
                KeepAliveInterval = TimeSpan.FromSeconds(120)
            };
            app.UseWebSockets(webSocketOptions);

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // WebSocket endpoint
            app.Map("/ws", async context =>
            {
                if (context.WebSockets.IsWebSocketRequest)
                {
                    using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
                    Console.WriteLine("WebSocket connected");

                    var buffer = new byte[1024 * 4];
                    while (webSocket.State == WebSocketState.Open)
                    {
                        var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Text)
                        {
                            var clientMessage = Encoding.UTF8.GetString(buffer, 0, result.Count);
                            Console.WriteLine($"Received: {clientMessage}");

                            var serverMessage = Encoding.UTF8.GetBytes($"Echo: {clientMessage}");
                            await webSocket.SendAsync(new ArraySegment<byte>(serverMessage), WebSocketMessageType.Text, true, CancellationToken.None);
                        }
                        else if (result.MessageType == WebSocketMessageType.Close)
                        {
                            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                            Console.WriteLine("WebSocket closed");
                        }
                    }
                }
                else
                {
                    context.Response.StatusCode = 400;
                }
            });

            // Redirect root to Swagger
            app.MapGet("/", context =>
            {
                context.Response.Redirect("/swagger");
                return Task.CompletedTask;
            });

            app.Run();
        }
    }
}
