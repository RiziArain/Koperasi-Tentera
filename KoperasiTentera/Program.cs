
using KoperasiTentera.Data;
using KoperasiTentera.Repositories.Implementations;
using KoperasiTentera.Repositories.Interfaces;
using KoperasiTentera.Services.Implementations;
using KoperasiTentera.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("DefaultConnection was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
// Repository registration
builder.Services.AddScoped(typeof(IRepository<>),typeof(Repository<>));

// Service registration
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
