using AutoMapper;
using BRS.BLL.Configurations;
using BRS.BLL.Interfaces;
using BRS.BLL.Profiles;
using BRS.BLL.Services;
using BRS.BLL.Services.Auth;
using BRS.BLL.Services.Bugs;
using BRS.BLL.Services.Notifications;
using BRS.BLL.Services.Projects;
using BRS.BLL.Services.Reports;
using BRS.BLL.Services.Stories;
using BRS.BLL.Services.Tasks;
using BRS.BLL.Services.Users;
using BRS.BLL.Services.WebSockets;
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Interfaces.NotificationRepo;
using BRS.DAL.Repositories.NotificationRepo;
using BRS.DAL.UnitOfWork;
using BRS.WebFramework.Middleware;
using BRS.WebFramework.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Net.WebSockets;
using System.Security.Claims;
using System.Text;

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

            // Localization
            builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

            // Supported cultures
            var supportedCultures = new[] { "en", "ar-EG" }
                .Select(c => new CultureInfo(c))
                .ToList();

            builder.Services.Configure<RequestLocalizationOptions>(o =>
            {
                o.DefaultRequestCulture = new RequestCulture("en");
                o.SupportedCultures = supportedCultures;
                o.SupportedUICultures = supportedCultures;

                // fallback when user not logged in
                o.RequestCultureProviders = new IRequestCultureProvider[]
                {
                    new QueryStringRequestCultureProvider(),   
                    new AcceptLanguageHeaderRequestCultureProvider()
                };
            });

            builder.Services.AddControllers();
            builder.Services.AddSingleton<WebSocketConnectionManager>();

            // CORS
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
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]
                        ?? throw new InvalidOperationException("JWT Secret Key is not configured"))),
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true,
                    RequireSignedTokens = true,
                    ValidateTokenReplay = true
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var tokenBlacklistService = context.HttpContext.RequestServices.GetRequiredService<ITokenBlacklistService>();
                        var tokenString = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

                        if (tokenBlacklistService.IsBlacklisted(tokenString))
                        {
                            context.Fail("Token has been revoked");
                            return;
                        }

                        var userIdClaim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        var tokenVersionClaim = context.Principal?.FindFirst("token_version")?.Value;

                        if (userIdClaim != null && tokenVersionClaim != null &&
                            int.TryParse(userIdClaim, out int userId) &&
                            int.TryParse(tokenVersionClaim, out int tokenVersion))
                        {
                            var unitOfWork = context.HttpContext.RequestServices.GetRequiredService<IUnitOfWork>();
                            var user = await unitOfWork.Users.GetByIdAsync(userId);
                            if (user == null || user.TokenVersion != tokenVersion)
                            {
                                context.Fail("Token version mismatch. Please log in again.");
                                return;
                            }
                        }
                    }
                };
            });

            // Authorization Policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("1"));

                options.AddPolicy("AdminOrDeveloper", policy =>
                    policy.RequireRole("1", "2"));

                options.AddPolicy("AdminOrTester", policy =>
                    policy.RequireRole("1", "3"));
            });

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Bugs Reporting System APIs",
                    Version = "v1",
                    Description = "API documentation for the Bug Reporting System",
                    Contact = new OpenApiContact
                    {
                        Name = "Your Team",
                        Email = "aya.r.gad.94@gmail.com"
                    }
                });
                c.OperationFilter<SwaggerLanguageQueryFilter>();

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and your token.",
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

                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
            });

            // AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(TaskProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(TaskHistoryProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(StoryProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectStatusProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectMemberProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugHistoryProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugCommentProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugAttachmentProfile).Assembly);

            // UoW + Services
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IRoleService, RoleService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
            builder.Services.AddScoped<IProjectMemberService, ProjectMemberService>();
            builder.Services.AddScoped<IStoryService, StoryService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<ITaskService, TaskService>();
            builder.Services.AddScoped<ITaskHistoryService, TaskHistoryService>();
            builder.Services.AddScoped<IBugHistoryService, BugHistoryService>();
            builder.Services.AddScoped<IBugAttachmentService, BugAttachmentService>();
            builder.Services.AddScoped<IBugCommentService, BugCommentService>();
            builder.Services.AddScoped<IBugService, BugService>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<INotificationService, NotificationService>();
            builder.Services.AddScoped<PdfReportService>();
            builder.Services.AddScoped<PdfProjectReportService>();

            builder.Services.AddSingleton<ITokenBlacklistService, TokenBlacklistService>();
            builder.Services.AddHostedService<RefreshTokenCleanupService>();

            // Configurations
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

            var app = builder.Build();

            // Middleware order (important!)
            app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);
            app.UseCors("AllowFrontend");

            if (app.Environment.IsDevelopment())
                app.UseDeveloperExceptionPage();
            else
                app.UseExceptionHandler("/error");

            app.UseHttpsRedirection();

            var webSocketOptions = new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(120) };
            app.UseWebSockets(webSocketOptions);

            app.UseRouting();

            app.UseAuthentication();
            app.UseMiddleware<UserCultureMiddleware>(); // <— NEW: user language from claims
            app.UseAuthorization();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "BRS API v1");
            });

            app.MapControllers();

            app.Map("/ws", async context =>
            {
                var manager = context.RequestServices.GetRequiredService<WebSocketConnectionManager>();

                if (context.WebSockets.IsWebSocketRequest)
                {
                    using var socket = await context.WebSockets.AcceptWebSocketAsync();
                    var socketId = manager.AddSocket(socket);
                    Console.WriteLine($"WebSocket connected: {socketId}");

                    var buffer = new byte[1024 * 4];
                    while (socket.State == WebSocketState.Open)
                    {
                        var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

                        if (result.MessageType == WebSocketMessageType.Close)
                        {
                            manager.RemoveSocket(socketId);
                            await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
                            Console.WriteLine($"WebSocket disconnected: {socketId}");
                        }
                    }
                }
                else
                {
                    context.Response.StatusCode = 400;
                }
            });

            app.MapGet("/", context =>
            {
                context.Response.Redirect("/swagger");
                return Task.CompletedTask;
            });

            app.Run();
        }
    }
}
