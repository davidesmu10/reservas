using System.Text;
using BookingApi.InMemory;
using BookingApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JwtService
builder.Services.AddSingleton<JwtService>();
builder.Services.AddScoped<EmailService>();

// Auth configuration
var key = builder.Configuration["Jwt:Key"];
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

// CORS
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowLocal", p =>
    {
        p.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
         .AllowAnyHeader()
         .AllowAnyMethod();
    });
});

// Configuración de Kestrel para escuchar en 5000 (solo HTTP)
builder.WebHost.ConfigureKestrel(opt =>
{
    opt.ListenAnyIP(5000); 
});

var app = builder.Build();

StaticStore.Seed(); // seed in-memory

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

// ? Eliminado app.UseHttpsRedirection(); para evitar 307
app.UseCors("AllowLocal");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
