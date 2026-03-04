using Microsoft.OpenApi;
using WebApi_Hugo_Nuñez_20241900216.Features.Canciones;


var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API CRUD Canciones",
        Version = "v1",
        Description = "Web API para gestionar canciones con operaciones CRUD"
    });
});

builder.Services.AddSingleton<CancionAppService>();

var app = builder.Build();

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();