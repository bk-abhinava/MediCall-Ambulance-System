using AmbulanceAPI.Data;
using Microsoft.EntityFrameworkCore;
using AmbulanceAPI.Services;
using AmbulanceAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// ✅ CONTROLLERS + SWAGGER
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ SERVICES
builder.Services.AddSingleton<RouteService>();

// ✅ DATABASE
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ✅ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("http://127.0.0.1:5500")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// ✅ MIDDLEWARE
app.UseCors("AllowFrontend");

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();


// 🚀 AUTO SEED + MIGRATE DB
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // ✅ Apply migrations automatically
    db.Database.Migrate();

    if (!db.Ambulances.Any())
    {
        var random = new Random();
        var ambulances = new List<Ambulance>();

        for (int i = 1; i <= 6; i++)
        {
            ambulances.Add(new Ambulance
            {
                VehicleNumber = $"KA01AB12{i}{i}",
                Latitude = 12.90 + random.NextDouble() * 0.2,
                Longitude = 77.50 + random.NextDouble() * 0.2,
                Status = "Available",
                Type = "Basic"
            });
        }

        db.Ambulances.AddRange(ambulances);
        db.SaveChanges();
    }
}


// 🚀 LIVE MOVEMENT (SAFE VERSION)
var randomGen = new Random();

var timer = new System.Threading.Timer(async _ =>
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var ambulances = db.Ambulances.ToList();

        foreach (var amb in ambulances)
        {
            amb.Latitude += (randomGen.NextDouble() - 0.5) * 0.01;
            amb.Longitude += (randomGen.NextDouble() - 0.5) * 0.01;
        }

        await db.SaveChangesAsync();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Timer Error: " + ex.Message);
    }

}, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));


app.Run();