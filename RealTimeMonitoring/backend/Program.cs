global using backend.Data;
global using backend.Utils;
global using backend.Dtos.Lookup;
global using backend.Dtos.Auth;
global using backend.Dtos.Sensor;
global using backend.Dtos.LLM;
global using backend.Dtos.Report;
global using backend.Dtos.Dashboard;
global using backend.Dtos.Setting;
global using backend.Models;
global using backend.Repositories.User;
global using backend.Repositories.Sensor;
global using backend.Repositories.Room;
global using backend.Repositories.Report;
global using backend.Repositories.Dashboard;
global using backend.Services.Auth;
global using backend.Services.Sensor;
global using backend.Services.Room;
global using backend.Services.LLM;
global using backend.Services.Notification;
global using backend.Services.Report;
global using backend.Services.Dashboard;
global using backend.Services.Setting;
global using backend.Hubs;

global using Microsoft.EntityFrameworkCore;
global using AutoMapper;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using backend.Services.Reports;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var dataSourceBuilder = new NpgsqlDataSourceBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
);
dataSourceBuilder.EnableDynamicJson();
var dataSource = dataSourceBuilder.Build();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseNpgsql(dataSource)
);

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Description = """Standard Authorization header using the Bearer scheme. Example: "bearer {token}" """,
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });

    c.OperationFilter<SecurityRequirementsOperationFilter>();
});
builder.Services.AddAutoMapper(typeof(Program).Assembly);
builder.Services.AddSignalR();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISensorService, SensorService>();
builder.Services.AddScoped<IRoomService, RoomService>();

builder.Services.AddScoped<ISensorEventService, SensorEventService>();
builder.Services.AddScoped<OpenRouterService>();

// builder.Services.AddHostedService<AnomalySuggestionWorker>();
// builder.Services.AddHostedService<NotificationWorker>();
// builder.Services.AddHostedService<AutoReportWorker>();

builder.Services.AddSingleton<EmailService>();
builder.Services.AddScoped<LineService>();
builder.Services.AddScoped<TelegramService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ISensorRepository, SensorRepository>();
builder.Services.AddScoped<IRoomRepository, RoomRepository>();

builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IReportRenderService, ReportRenderService>();
builder.Services.AddSingleton<ReportHtmlRenderer>();
builder.Services.AddSingleton<PdfService>();

builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<ISettingsService, SettingsService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(
                builder.Configuration.GetSection("AppSettings:Token").Value!
            )
        ),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddHttpClient<OpenRouterService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173") // frontend
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowFrontend");


app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapHub<SensorEventHub>("/hubs/sensor-events");

app.MapControllers();

app.Run();