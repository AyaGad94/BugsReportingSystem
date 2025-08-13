using AutoMapper;
using BRS.BLL.Configurations;
using BRS.BLL.Interfaces.Notifications;
using BRS.BLL.Interfaces.Projects;
using BRS.BLL.Services.Notifications;
using BRS.BLL.Services.Projects;
using BRS.BLL.Services.Stories;
using BRS.BLL.Services.Users;
using BRS.DAL.Data;
using BRS.DAL.Interfaces;
using BRS.DAL.Interfaces.Projects;
using BRS.DAL.Interfaces.Stories;
using BRS.DAL.Repositories.Projects;
using BRS.DAL.Repositories.Stories;
using BRS.DAL.UnitOfWork;
git checkout -b new- full - project
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Register AutoMapper
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Register UnitOfWork and Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectStatusRepository, ProjectStatusRepository>();

// Register Services
builder.Services.AddScoped<IProjectService, ProjectService>();

builder.Services.AddScoped<IProjectStatusService, ProjectStatusService>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectStatusRepository, ProjectStatusRepository>();
builder.Services.AddScoped<IStoryService, StoryService>();
builder.Services.AddScoped<IStoryRepository, StoryRepository>();
builder.Services.AddAutoMapper(typeof(RoleProfile).Assembly);
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddAutoMapper(typeof(UserProfile).Assembly);



builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();