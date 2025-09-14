using Microsoft.EntityFrameworkCore;
using NotesTenantApi.Data;
using NotesTenantApi.Middleware;
using NotesTenantApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext - using SQLite file
var dbPath = builder.Configuration.GetValue<string>("SqliteDbPath") ?? "notes.db";
builder.Services.AddDbContext<NotesDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}"));

// Tenant provider (scoped per request)
builder.Services.AddScoped<ITenantProvider, TenantProvider>();

var app = builder.Build();

// Ensure DB created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotesDbContext>();
    db.Database.EnsureCreated();
}

// Middleware to require tenant header
app.UseMiddleware<TenantMiddleware>();

if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
