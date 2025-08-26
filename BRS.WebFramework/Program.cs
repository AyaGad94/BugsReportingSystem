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
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.UnitOfWork;
using BRS.DAL.Interfaces.Bugs;
using BRS.DAL.Repositories.Bugs; // why #AA
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Net.WebSockets;
using BRS.BLL.Services;
using System.Security.Claims;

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

            //// Add CORS
            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowAll", policy =>
            //    {
            //        policy.AllowAnyOrigin()
            //              .AllowAnyMethod()
            //              .AllowAnyHeader();
            //    });
            //});

            // Configure JWT Authentication
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                //options.SaveToken = true; // save the token in the request
                //options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true, // check the issuer of the token
                    ValidateAudience = true, // check the audience of the token
                    ValidateLifetime = true, // check the lifetime of the token
                    ValidateIssuerSigningKey = true, // check the signature of the token
                    ValidIssuer = builder.Configuration["Jwt:Issuer"], // issuer of the token
                    ValidAudience = builder.Configuration["Jwt:Audience"], // audience of the token
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"] ?? throw new InvalidOperationException("JWT Secret Key is not configured"))), // key to sign the token (reverse of the creat ion)
                    ClockSkew = TimeSpan.Zero, // No tolerance for clock skew - tokens must be exactly valid
                    RequireExpirationTime = true, // Token must have expiration time
                    RequireSignedTokens = true, // Token must be signed
                    ValidateTokenReplay = true // Prevent token replay attacks
                };

                // Add custom token validation to check the blacklist and token version
                options.Events = new JwtBearerEvents
                {
                    //OnTokenValidated = context =>
                    //{
                    //    var tokenBlacklistService = context.HttpContext.RequestServices.GetRequiredService<ITokenBlacklistService>();
                    //    var token = context.SecurityToken as JwtSecurityToken;
                    //    var tokenString = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

                    //    if (tokenBlacklistService.IsBlacklisted(tokenString))
                    //    {
                    //        // If token is blacklisted, invalidate the authentication
                    //        context.Fail("Token has been revoked");
                    //    }

                    //    //return Task.CompletedTask;
                    //}
                    OnTokenValidated = async context =>
                    {
                        var tokenBlacklistService = context.HttpContext.RequestServices.GetRequiredService<ITokenBlacklistService>();
                        var token = context.SecurityToken as JwtSecurityToken;
                        var tokenString = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

                        if (tokenBlacklistService.IsBlacklisted(tokenString))
                        {
                            // If token is blacklisted, invalidate the authentication
                            context.Fail("Token has been revoked");
                            return;
                        }

                        // Check token version
                        var userIdClaim = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        var tokenVersionClaim = context.Principal?.FindFirst("token_version")?.Value;

                        if (userIdClaim != null && tokenVersionClaim != null)
                        {
                            if (int.TryParse(userIdClaim, out int userId) && int.TryParse(tokenVersionClaim, out int tokenVersion))
                            {
                                var unitOfWork = context.HttpContext.RequestServices.GetRequiredService<IUnitOfWork>();
                                var user = await unitOfWork.Users.GetByIdAsync(userId);

                                if (user == null || user.TokenVersion != tokenVersion)
                                {
                                    // Token version mismatch or user not found, force re-login
                                    context.Fail("Token version mismatch. Please log in again.");
                                    return;
                                }
                            }
                        }
                    }
                };
            });

            //Configure Authorization Policies
            builder.Services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("1"));

                options.AddPolicy("AdminOrDeveloper", policy =>
                    policy.RequireRole("1", "2"));

                options.AddPolicy("AdminOrTester", policy =>
                    policy.RequireRole("1", "3"));

                //options.AddPolicy("AllUsers", policy =>
                //    policy.RequireRole("Admin", "Developer", "Tester"));
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { 
                    //Title = "BRS Backend API", Version = "v1" 
                    Title = "Bugs Reporting System API",
                    Version = "v1",
                    Description = "API documentation for the Bug Reporting System",
                    Contact = new OpenApiContact
                    {
                        Name = "Your Team",
                        Email = "aya.r.gad.94@gmail.com"
                    }
                            
                });

                // Configure Swagger to use JWT Authentication
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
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



            // Add AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            // Register AutoMapper profiles
            builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(TaskProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(StoryProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectMemberProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectStatusProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ProjectProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugAttachmentProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(BugProfile).Assembly);
            // Register Unit of Work
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
          
            builder.Services.AddScoped<IBugRepository, BugRepository>(); ///WHY

            // Register Services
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

            // Configurations
            builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

            var app = builder.Build();

            // Swagger (enabled in all environments)
            //app.UseSwagger();
            //app.UseSwaggerUI();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.UseSwagger();
            //    app.UseSwaggerUI();
            //}
            
            // Enable Swagger in all environments
            app.UseSwagger();
            app.UseSwaggerUI(c =>


            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "BRS API v1");
                //c.RoutePrefix = string.Empty; // Swagger UI opens at root
            });

            app.UseHttpsRedirection();
            //enable websocket
            var webSocketOptions = new WebSocketOptions
            {
                KeepAliveInterval = TimeSpan.FromSeconds(120)
            };
            
            app.UseWebSockets(webSocketOptions);

            //// Use CORS
            //app.UseCors("AllowAll");

            app.UseRouting();

            app.UseAuthentication(); // need to check JWT token

            app.UseAuthorization();

            // Map API routes
            app.MapControllers();

                        
            //mapping a websocket endpoint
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

            // Optional: root redirect to Swagger
            app.MapGet("/", context =>
            {
               context.Response.Redirect("/swagger");
               return Task.CompletedTask;
            });

            app.Run();
        }
    }
}

/*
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
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Deployment
// Load configuration
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// SQL
builder.Services.AddDbContext<BRSDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// API Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swagger =>
{
    swagger.SwaggerDoc("v1", new OpenApiInfo { Title = "BRS Backend API", Version = "v1" });

    // Configure Swagger to use JWT Authentication
    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BRSDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

//builder.Services.AddIdentity<User, IdentityRole>()
//.AddEntityFrameworkStores<BRSDbContext>();
//.AddDefaultTokenProviders(); // will use it if i will implement forget password 

// to enable that the attribute : // [Authorize] use the JWT token in check Authentication (default cookiee)
// check the token
// All work using a valid JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; // use JWT token to authenticate (is it valid signature)
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // redirect to the login again
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme; // use JWT token as default scheme
}).AddJwtBearer(options =>
{
    options.SaveToken = true; // save the token in the request
    options.RequireHttpsMetadata = true;
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true, // check the issuer of the token
        ValidateAudience = true, // check the audience of the token
        ValidateLifetime = true, // check the lifetime of the token
        ValidateIssuerSigningKey = true, // check the signature of the token
        ValidIssuer = builder.Configuration["Jwt:Issuer"], // issuer of the token
        ValidAudience = builder.Configuration["Jwt:Audience"], // audience of the token
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])), // key to sign the token (reverse of the creat ion)
        ClockSkew = TimeSpan.Zero, // No tolerance for clock skew - tokens must be exactly valid
        RequireExpirationTime = true, // Token must have expiration time
        RequireSignedTokens = true, // Token must be signed
        ValidateTokenReplay = true // Prevent token replay attacks
    };

    // Add events to log JWT validation
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"[JWT] Authentication failed: {context.Exception.Message}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"[JWT] Token validated successfully for user: {context.Principal?.Identity?.Name}");
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine($"[JWT] Challenge issued: {context.Error}, {context.ErrorDescription}");
            return Task.CompletedTask;
        }
    };
});


// AutoMapper
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.UserProfile).Assembly);
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.TaskProfile).Assembly);
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.StoryProfile).Assembly);
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.RoleProfile).Assembly);
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.ProjectMemberProfile).Assembly);
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.ProjectStatusProfile).Assembly);
builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.ProjectProfile).Assembly);
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
//builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
//builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);

// Register Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
builder.Services.AddScoped<IProjectMemberService, ProjectMemberService>();
builder.Services.AddScoped<IStoryService, StoryService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddHostedService<RefreshTokenCleanupService>();

// Configurations
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

var app = builder.Build();

// Swagger (enabled in all environments)
//app.UseSwagger();
//app.UseSwaggerUI();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

// Add blacklist token validation middleware BEFORE authentication
app.UseMiddleware<BRS.BLL.Middleware.BlacklistTokenMiddleware>();

app.UseAuthentication(); // need to check JWT token

app.UseAuthorization();

// Map API routes
app.MapControllers();

// Optional: root redirect to Swagger
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});

app.Run();
/*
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
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.UnitOfWork;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net.WebSockets;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Load configuration
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// Log JWT config values
Console.WriteLine($"Issuer: {builder.Configuration["Jwt:Issuer"]}");
Console.WriteLine($"Audience: {builder.Configuration["Jwt:Audience"]}");
Console.WriteLine($"SecretKey: {builder.Configuration["Jwt:SecretKey"]}");

// SQL
builder.Services.AddDbContext<BRSDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//a5r 7ga

// AutoMapper
builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);
builder.Services.AddAutoMapper(typeof(TaskProfile).Assembly);
builder.Services.AddAutoMapper(typeof(StoryProfile).Assembly);
builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ProjectMemberProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ProjectStatusProfile).Assembly);
builder.Services.AddAutoMapper(typeof(ProjectProfile).Assembly);
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
//builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
//builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);

// Register Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
builder.Services.AddScoped<IProjectMemberService, ProjectMemberService>();
builder.Services.AddScoped<IStoryService, StoryService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddHostedService<RefreshTokenCleanupService>();

// Configurations
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"] ?? "")),
        ClockSkew = TimeSpan.Zero,
        RequireExpirationTime = true,
        RequireSignedTokens = true,
        ValidateTokenReplay = true
    };
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"[JWT] Authentication failed: {context.Exception.Message}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"[JWT] Token validated for user: {context.Principal?.Identity?.Name}");
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine($"[JWT] Challenge: {context.Error}, {context.ErrorDescription}");
            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            // Check if token is blacklisted before processing
            var token = context.Token;
            if (!string.IsNullOrEmpty(token))
            {
                var authService = context.HttpContext.RequestServices.GetService<BRS.BLL.Interfaces.IAuthService>();
                if (authService != null && authService.IsBlacklisted(token))
                {
                    context.Fail("Token has been revoked");
                    return Task.CompletedTask;
                }
            }
            return Task.CompletedTask;
        }
    };
});

// Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(swagger =>
{
    swagger.SwaggerDoc("v1", new OpenApiInfo { Title = "BRS Backend API", Version = "v1" });
    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });
    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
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

var app = builder.Build();

//Global Exception Logging
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[Global Exception] {ex.Message}");
        await context.Response.WriteAsync("Internal Server Error: " + ex.Message);
        throw;
    }
});

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "BRS Backend API V1");
    c.RoutePrefix = "swagger";
});
//

//enable websocket
var webSocketOptions = new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(120)
};

app.UseWebSockets(webSocketOptions);


app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


//mapping a websocket endpoint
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

//  Simple test endpoint
app.MapGet("/test", () => "API is alive");

// Optional: redirect root to Swagger
app.MapGet("/", context =>
{
    context.Response.Redirect("/swagger");
    return Task.CompletedTask;
});

app.Run();
*/
