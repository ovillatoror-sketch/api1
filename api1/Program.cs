using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using api1.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// enable controllers with views so Razor views can be served
builder.Services.AddControllersWithViews();

// Configure Oracle connection and repository
var oracleConn = builder.Configuration.GetConnectionString("Oracle") ?? throw new InvalidOperationException("Connection string 'Oracle' not found. Configure it in appsettings.json or via 'dotnet user-secrets'.");
builder.Services.AddTransient<IDbConnection>(_ => new OracleConnection(oracleConn));
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();
builder.Services.AddScoped<IDescuentoRepository, DescuentoRepository>();
builder.Services.AddScoped<IIngresoRepository, IngresoRepository>();
builder.Services.AddScoped<IAsociadoRepository, AsociadoRepository>();
builder.Services.AddScoped<IAhorroRepository, AhorroRepository>();
builder.Services.AddScoped<IDevolucionRepository, DevolucionRepository>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<IAbonoRepository, AbonoRepository>();
builder.Services.AddScoped<IPlanillaRepository, PlanillaRepository>();
builder.Services.AddScoped<IPlanillaDetalleRepository, PlanillaDetalleRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.UseStaticFiles();

// map default route for controllers with views
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
