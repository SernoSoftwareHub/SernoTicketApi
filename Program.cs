using Microsoft.EntityFrameworkCore;
using SernoTicket.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); // Swagger explorer
builder.Services.AddSwaggerGen(); // Swagger generator

// DbContext baðlama
builder.Services.AddDbContext<MyAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS policy ekle
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", builder =>
    {
        builder
            .WithOrigins("http://localhost:4200") // Angular’ýn portu
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();       // Swagger JSON
    app.UseSwaggerUI();     // Swagger UI
}

app.UseHttpsRedirection();

// CORS kullan
app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
