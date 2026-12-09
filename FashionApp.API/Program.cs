using FashionApp.API.Data;
using Microsoft.EntityFrameworkCore;
using FashionApp.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<IClothingService, ClothingService>();

builder.Services.AddDbContext<FashionDbContext>(options =>
    options.UseSqlServer(
        "Server=DESKTOP-LBMPM6F\\SQLEXPRESS;Database=FashionAppDb;Trusted_Connection=True;TrustServerCertificate=True"));
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
