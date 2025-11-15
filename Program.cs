
using MongoDB.Driver;
using QueueManager.Infrastructure;
using QueueManager.Infrastructure.Persistence;
using QueueManager.Domain.Entities;
using MediatR;
using System.Reflection;
using QueueManager.Application.Mapping;
using Microsoft.OpenApi;
using QueueManager.Application.Behaviors;
using FluentValidation;
using QueueManager.Application.Commands;

var builder = WebApplication.CreateBuilder(args);

// Connecting to MongoDB
// "במטלה זו השתמשתי ב־MongoClient כ־Singleton וב־Repository כ־Scoped, 
// שזה מספיק לפרויקט קטן. בפרויקטים גדולים יותר הייתי מממשת 
// MongoContext/UnitOfWork לניהול חיבורים וטרנזקציות בצורה יותר מסודרת."
builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));
MongoSettings mongoSettings = builder.Configuration.GetSection("MongoSettings").Get<MongoSettings>() !;

MongoClient client = new MongoClient(mongoSettings.ConnectionString);
var database = client.GetDatabase(mongoSettings.DatabaseName);

builder.Services.AddSingleton(database);
builder.Services.AddScoped<IMongoRepository<Queue>>(sp =>
    new MongoRepository<Queue>(database, mongoSettings.QueuesCollection));

// Behaviors- Logs $ Validations
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LogsBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddValidatorsFromAssemblyContaining<CreateQueueCommandValidator>();

// Mapper
builder.Services.AddAutoMapper(typeof(QueueProfile));

// MediatR
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// Swagger Documentation
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Queue Manager API",
        Version = "v1",
        Description = " ניהול תורים – יצירה, צפייה, עדכון ומחיקה של תורים במערכת. ",
    });
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});


var app = builder.Build();


app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Queue Manager API v1");
    options.RoutePrefix = string.Empty;
});

app.MapControllers();

app.Run();