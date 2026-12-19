using JobTrack.Api.Endpoints;
using JobTrack.Application.JobApplications;
using JobTrack.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Bağlantı cümlesi koda yazılmaz, ayar dosyasından (ya da ortam değişkeninden) okunur.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("'Default' bağlantı cümlesi tanımlı değil.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<CreateJobApplicationHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapJobApplicationEndpoints();

app.Run();
