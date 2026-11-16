using System.Text;
using BankingLite.Api.Data;
using BankingLite.Api.Interface;
using BankingLite.Api.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter JWT token like: {your token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    // Only apply auth to [Authorize] endpoints
    options.OperationFilter<AuthorizeCheckOperationFilter>();
});
// Get current environment from configuration
var currentDB = builder.Configuration["currentDB"];
//Console.WriteLine($"Current DB from Config: {currentDB}");
bool isSQL = currentDB == "SQL" ? true : false;

if (isSQL)
{
    // Get MySQL password from environment variable
    string mysqlPassword = Environment.GetEnvironmentVariable("MYSQL_ROOT_PASSWORD") ?? throw new InvalidOperationException("Environment variable MYSQL_ROOT_PASSWORD is not set.");
    //Console.WriteLine($"__DB_PASSWORD__: {mysqlPassword}");

    string connectionString = builder.Configuration.GetConnectionString("Conn") ?? "";

    //Inject MySQL password dynamically into connection string
    if (!string.IsNullOrWhiteSpace(mysqlPassword) && connectionString.Contains("__DB_PASSWORD__"))
    {
        connectionString = connectionString.Replace("__DB_PASSWORD__", mysqlPassword);
    }

    //Console.WriteLine($"ConnectionString: {connectionString}");
    //Console.WriteLine($"Running using MySQL");
    builder.Services.AddDbContext<BankingLiteDbContext>(options =>
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
}
else
{
    //Console.WriteLine($"Running using In-Memory DB)");
    builder.Services.AddDbContext<BankingLiteDbContext>(options =>
        options.UseInMemoryDatabase("BankingLiteDb"));
}
// Register repositories
builder.Services.AddScoped<IUserRepo, UserRepo>();
builder.Services.AddScoped<IAccountRepo, AccountRepo>();
builder.Services.AddScoped<ITransactionRepo, TransactionRepo>();
builder.Services.AddScoped<IExternalPaymentRepo, ExternalPaymentRepo>();

// Add CORS
// builder.Services.AddCors(options =>
// {
//     options.AddDefaultPolicy(policy =>
//     {
//         policy.AllowAnyOrigin()
//               .AllowAnyHeader()
//               .AllowAnyMethod();
//     });
// });

// JWT Authentication configuration
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings.GetValue<string>("Key");
if (string.IsNullOrEmpty(jwtKey))
    throw new InvalidOperationException("Jwt:Key is not configured. Add it in appsettings.json.");

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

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
        ValidIssuer = jwtSettings.GetValue<string>("Issuer"),
        ValidAudience = jwtSettings.GetValue<string>("Audience"),
        IssuerSigningKey = key
    };
});

var app = builder.Build();

if (isSQL)
{
    // Apply pending migrations at runtime
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<BankingLiteDbContext>();
        dbContext.Database.Migrate();
    }
}

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
