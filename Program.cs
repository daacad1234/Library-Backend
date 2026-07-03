using LibraryAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add controllers and Swagger (lets you test endpoints in the browser)
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the database context (this is what enables LINQ + Entity Framework Core)
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryDB")));

// Allow the React app (running on a different port) to call this API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Swagger is always on - lets you test every endpoint in the browser
app.UseSwagger();
app.UseSwaggerUI();

// NOTE: No app.UseHttpsRedirection() here on purpose.
// This project runs on plain HTTP (see launchSettings.json) so that
// React can call it without dealing with untrusted dev certificates.

app.UseCors("AllowReact");
app.MapControllers();

app.Run();
