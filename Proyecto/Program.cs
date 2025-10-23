using Proyecto.Data;
using Proyecto.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

AppContext.SetSwitch("System.Net.Sockets.UseIPv6", false);
// Base de datos
var connectionString = builder.Configuration.GetConnectionString("Database");
builder.Services.AddDbContext<Database>(options => options.UseNpgsql(connectionString));

builder.Services.AddSingleton<CloudinaryService>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new CloudinaryService(config);
});


// Limitar tamaño de archivos
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600; // 100 MB
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("myApp", policyBuilder =>
    {
        policyBuilder.WithOrigins("http://127.0.0.1:5500");
        policyBuilder.AllowAnyHeader();
        policyBuilder.AllowAnyMethod();
        policyBuilder.AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ...
var app = builder.Build();

// Sacar Swagger de la condición de desarrollo
app.UseSwagger();
app.UseSwaggerUI(); 

if (app.Environment.IsDevelopment())
{
    // Este bloque ahora está vacío, o solo tiene lógica de desarrollo.
}

//app.UseHttpsRedirection();
if (!app.Environment.IsProduction())
{
    // Solo se ejecuta en Desarrollo. En Render (Producción) se ignora.
    app.UseHttpsRedirection();
}

app.UseCors("myApp");
app.UseAuthorization();
app.MapControllers();
app.Run();
