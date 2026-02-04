using AppControlVehiculos.AccesoDatos.Models;
using AppControlVehiculos.Negocio.Implementaciones;
using AppControlVehiculos.Negocio.Interfaces;
using AppControlVehiculos.Repositorio.Implementaciones;
using AppControlVehiculos.Repositorio.Intefaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<DbAbb191BdvehiculosContext>(opt =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("cn"));
});

builder.Services.AddScoped<IModeloRepositorio, ModeloRepositorio>();
builder.Services.AddScoped<IMarcaRepositorio, MarcaRepositorio>();

builder.Services.AddScoped<IModeloNegocio, ModeloNegocio>();
builder.Services.AddScoped<IMarcaNegocio, MarcaNegocio>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
