using CvAnalysisApi;
using CvAnalysisApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE CONFIGURATION
// This creates a file named 'recruitment.db' in your project folder
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=recruitment.db"));

// 2. CORE SERVICES
builder.Services.AddScoped<ICvParserService, CvParserService>();
builder.Services.AddScoped<ITextChunkerService, TextChunkerService>();
builder.Services.AddScoped<IBiasDetectionService, BiasDetectionService>();
builder.Services.AddHttpClient<IEmbeddingService, HuggingFaceEmbeddingService>();

// 3. SECURITY (CORS)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// 4. AUTO-CREATE DATABASE
// This ensures the database file and tables exist on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.MapControllers();

app.Run();