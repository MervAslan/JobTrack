using System.Text.Json.Serialization;
using FluentValidation;
using JobTrack.Api.Endpoints;
using JobTrack.Api.ExceptionHandling;
using JobTrack.Application.JobApplications;
using JobTrack.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog: yapılandırılmış loglama. Ayarlar appsettings dosyasından da değiştirilebilir.
builder.Host.UseSerilog((context, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// Bağlantı cümlesi koda yazılmaz, ayar dosyasından (ya da ortam değişkeninden) okunur.
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("'Default' bağlantı cümlesi tanımlı değil.");

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<CreateJobApplicationHandler>();
builder.Services.AddScoped<GetJobApplicationsHandler>();
builder.Services.AddScoped<GetJobApplicationByIdHandler>();
builder.Services.AddScoped<ChangeJobApplicationStatusHandler>();
builder.Services.AddScoped<DeleteJobApplicationHandler>();
builder.Services.AddScoped<UpdateJobApplicationNotesHandler>();
builder.Services.AddScoped<IValidator<CreateJobApplicationCommand>, CreateJobApplicationValidator>();
builder.Services.AddScoped<UpdateJobApplicationHandler>();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ValidationExceptionHandler>();
builder.Services.AddProblemDetails();
// Enum'lar JSON'da sayı yerine isim olarak görünsün ("Applied" gibi).
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

// Her HTTP isteği için tek satır log: metot, adres, durum kodu ve süre.
app.UseSerilogRequestLogging();

// Hata yakalayan middleware en başta olmalı ki sonrasındaki her şeyi kapsasın.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapJobApplicationEndpoints();

app.Run();
