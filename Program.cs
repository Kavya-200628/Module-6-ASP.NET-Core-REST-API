using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using VehicleServiceManagement.Api.DAL;
using VehicleServiceManagement.Api.IRepository;
using VehicleServiceManagement.Api.Repository;
using VehicleServiceManagement.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// Register DAL DbContext (EF Core In-Memory)
builder.Services.AddDbContext<VehicleServiceDbContext>(options =>
    options.UseInMemoryDatabase("VehicleServiceManagementDb"));

// Register Repository and Service Layers
builder.Services.AddScoped<IVehicleServiceOrderRepository, VehicleServiceOrderRepository>();
builder.Services.AddScoped<IVehicleServiceOrderService, VehicleServiceOrderService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure sample seed data is initialized
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<VehicleServiceDbContext>();
    dbContext.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
