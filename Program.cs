using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using trilha_net_api_desafio2.Context;

var builder = WebApplication.CreateBuilder(args);

// Add connection string
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'ConexaoPadrao' não encontrada ou vazia. Verifique o appsettings.json.");
}

builder.Services.AddDbContext<OrganizadorContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())); 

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
