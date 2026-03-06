using Azure.Identity;
using BulleMVP.Models;
using BullEMVP;
using BullEMVP.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Conectar Key Vault
var keyVaultUrl = "https://bulle-keyvault.vault.azure.net/";
builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUrl), new DefaultAzureCredential());

builder.Services.AddControllers();
builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = $"InstrumentationKey={builder.Configuration["AppInsightsKey"]}";
}); 
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.CustomSchemaIds(type => type.FullName);
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
});
builder.Services.AddScoped<BlobService>();
builder.Services.AddScoped<VisionService>();
builder.Services.AddScoped<WeatherService>();

// Conectar Azure SQL
builder.Services.AddDbContext<BulleContext>(options =>
    options.UseSqlServer(builder.Configuration["BulleDB"]));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();