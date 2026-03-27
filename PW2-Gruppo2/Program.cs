using Scalar.AspNetCore;
using PW2_Gruppo2.Data;
using PW2_Gruppo2.Dto; // Assicurati che questo namespace sia corretto per il tuo Mapper

var builder = WebApplication.CreateBuilder(args);

// 1. Registrazione CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. Registrazione dei Controller
builder.Services.AddControllers();

builder.Services.AddSingleton<Mapper>();

// 4. OpenAPI e Database
builder.Services.AddOpenApi();
string? connStr = builder.Configuration.GetConnectionString("Default");
builder.Services.AddSqlServer<CRM_DbContext>(connStr);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();