using training_service.Models;
using training_service.Services;
using MongoDB.Driver;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var connection_string_database = Environment.GetEnvironmentVariable("db_connection_string");
builder.Services.AddSingleton<IMongoClient>(new MongoClient(connection_string_database));

builder.Services.AddSingleton<IDataBaseSettings>(
    new TraningsDataBaseSettings(
         Environment.GetEnvironmentVariable("collectoin_coaches") ?? "coaches",
         Environment.GetEnvironmentVariable("collectoin_trainings") ?? "trainings",
         Environment.GetEnvironmentVariable("db_name") ?? "db"
        )
    );
builder.Services.AddSingleton<TrainingService>();
builder.Services.AddSingleton<CoachService>();


builder.Services.AddMetrics();
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource
        .AddService(serviceName: builder.Environment.ApplicationName))
    .WithMetrics(metrics =>
    {
        metrics
            .AddAspNetCoreInstrumentation()
            .AddRuntimeInstrumentation()
            .AddHttpClientInstrumentation()
            .AddPrometheusExporter();
    });
builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection(); 
app.UseAuthorization();    

app.MapControllers();
app.MapPrometheusScrapingEndpoint();

app.Run();