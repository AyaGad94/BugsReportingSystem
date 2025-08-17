using AutoMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi.Models;
using BRS.BLL.Services.Implements;
using BRS.BLL.Services.Interfaces;
using BRS.DAL.Models;
using BRS.DAL.UnitOfWork.Implements;
using BRS.DAL.UnitOfWork.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using System.Text;
using BRS.BLL.Configurations;
using BRS.BLL.Interfaces.Notifications;
using BRS.BLL.Interfaces.Projects;
using BRS.BLL.Services.Notifications;
using BRS.BLL.Services.Projects;
using BRS.BLL.Services.Stories;
using BRS.BLL.Services.Tasks;
using BRS.BLL.Services.Users;
using BRS.BLL.Interfaces;
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Repositories.Projects;
using BRS.DAL.Repositories.Stories;
using BRS.DAL.UnitOfWork;
using DALContracts = BRS.DAL.Interfaces;

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Load configuration
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);

// Repositories
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectStatusRepository, ProjectStatusRepository>();
builder.Services.AddScoped<IStoryRepository, StoryRepository>();

builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITaskService, TaskService>();

builder.Services.AddScoped<IProjectMemberService, ProjectMemberService>();

// UnitOfWork
builder.Services.AddScoped<DALContracts.IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
builder.Services.AddScoped<IStoryService, StoryService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Configurations
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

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

builder.Services.AddAutoMapper(typeof(BRS.BLL.Profiles.UserProfile).Assembly);
//builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
//builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Register Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddHostedService<RefreshTokenCleanupService>();

var app = builder.Build();

// Swagger (enabled in all environments)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseRouting();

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
