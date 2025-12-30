using Microsoft.EntityFrameworkCore;
using SimpleAuthApi.Data;

var builder = WebApplication.CreateBuilder(args);

// DATABASE POSTGRES
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// CONTROLLER
builder.Services.AddControllers();

// CORS (UNTUK REACT)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseCors("AllowFrontend");

app.MapControllers();

app.Run();
