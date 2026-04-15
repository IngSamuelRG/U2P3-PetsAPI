using Microsoft.EntityFrameworkCore;
using U2P3_PetsAPI.Models.Pets;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// CONEXIÓN
builder.Services.AddDbContext<PetsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbContext")));

// 🔥 SOLUCIÓN AL ERROR 500 (IMPORTANTE)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();