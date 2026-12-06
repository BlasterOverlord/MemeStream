using MemeStreamApi.data;
using Microsoft.EntityFrameworkCore;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi;
using MemeStreamApi.services;
using MemeStreamApi.hubs;
using Microsoft.AspNetCore.SignalR;
using Npgsql;

Env.Load();
var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Missing required setting Jwt__Key.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Missing required setting Jwt__Issuer.");
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Missing required setting Jwt__Audience.");
var connectionString = builder.Configuration.GetConnectionString("MemeStreamDb");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Missing required connection string ConnectionStrings__MemeStreamDb.");
}

if (jwtKey.Length < 32 || jwtKey.Contains("replace", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("Jwt__Key must be a private random value of at least 32 characters.");
}

var frontendUrl = (builder.Configuration["FRONTEND_URL"] ?? "http://localhost:5173").TrimEnd('/');
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && (path.StartsWithSegments("/chathub") || path.StartsWithSegments("/notificationhub")))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };

});

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MemeStream API",
        Version = "v1",
        Description = "API for MemeStream social media application"
    });

    // Define the JWT Bearer authentication scheme
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    // Apply the JWT Bearer authentication globally to all operations
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
// Add response compression
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
    options.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
    options.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/json", "text/json", "text/plain", "text/html" });
});

// Configure Gzip compression level
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Optimal;
});

// Configure Brotli compression level
builder.Services.Configure<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Optimal;
});

builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();
var postgresOptions = new NpgsqlConnectionStringBuilder(connectionString);
if (!postgresOptions.ContainsKey("Max Auto Prepare"))
{
    postgresOptions.MaxAutoPrepare = 0;
}
if (!postgresOptions.ContainsKey("Keepalive"))
{
    postgresOptions.KeepAlive = 30;
}
if (!postgresOptions.ContainsKey("Connection Idle Lifetime"))
{
    postgresOptions.ConnectionIdleLifetime = 60;
}
builder.Services.AddDbContext<MemeStreamDbContext>(options =>
    options.UseNpgsql(postgresOptions.ConnectionString, npgsql =>
        npgsql.EnableRetryOnFailure(
            maxRetryCount: 3,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorCodesToAdd: null)));

// Register meme detection service
builder.Services.AddScoped<IMemeDetectionService, MemeDetectionService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// Register notification services
builder.Services.AddScoped<INotificationService, NotificationService>();

// Register LaughScore service
builder.Services.AddScoped<ILaughScoreService, LaughScoreService>();

builder.Services.AddSignalR();
builder.Services.AddSingleton<IUserIdProvider, UserIdProvider>();




builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins(frontendUrl, "http://localhost:5173") // Production and development URLs
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});
var app = builder.Build();

Directory.CreateDirectory("Uploads");

// Auto-run migrations on startup (for production deployment)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MemeStreamDbContext>();
    dbContext.Database.Migrate();
    app.Logger.LogInformation("Database migrations applied successfully.");
}

app.UseCors("AllowFrontend");

// Use response compression
app.UseResponseCompression();

// Add health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }));

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<ChatHub>("/chathub");
app.MapHub<NotificationHub>("/notificationhub");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

// app.UseHttpsRedirection();



app.Run();

