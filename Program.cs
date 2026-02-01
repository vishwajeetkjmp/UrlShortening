using Microsoft.EntityFrameworkCore;
using UrlShortenerApi.Data;
using UrlShortenerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// MVC + Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=UrlShortener.db"));

// Services
builder.Services.AddScoped<IUrlShortenerService, UrlShortenerService>();

var app = builder.Build();

// Create DB if not exists
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// IMPORTANT: Routing middleware
app.UseRouting();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Authorization (even if unused)
app.UseAuthorization();

// IMPORTANT: Endpoint mapping
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
