using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GameStore.REST",
        Version = "v1"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();

app.UseSwaggerUI();

// ВАЖЛИВО:
// HTTPS redirection вимкнено,
// щоб Swagger працював без помилки CORS.
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();