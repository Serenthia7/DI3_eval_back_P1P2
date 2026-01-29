using System.Reflection;
using Mapster;
using MapsterMapper;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestService.Application.Features.Consumers;
using QuestService.Application.Features.Quests.Commands;
using QuestService.Application.Features.Quests.Sagas;
using QuestService.Domain.Events;
using QuestService.Infrastructure.Interfaces;
using QuestService.Infrastructure.Persistence;
using QuestService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var config = new TypeAdapterConfig();

config.Default.AddDestinationTransform(DestinationTransform.EmptyCollectionIfNull);

config.Scan(Assembly.GetExecutingAssembly());

config.Compile();
builder.Services.AddSingleton(config);
builder.Services.AddScoped<IMapper, Mapper>();

builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(CreateQuestCommandHandler).Assembly));

builder.Services.AddDbContext<QuestDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Scoped
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("cors",corsPolicyBuilder =>
        {
            corsPolicyBuilder
                .AllowAnyOrigin()
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

builder.Services.AddMassTransit(x =>
{
    // Enregistrer le consumer
    x.AddConsumer<CompleteDungeonConsumer>();

    // Enregistrer la Saga State Machine
    x.AddSagaStateMachine<QuestProgressSaga, QuestProgressSagaState>()
        .InMemoryRepository(); 
    
    // RabbitMQ
    x.UsingRabbitMq((context, cfg) =>
    {
        // URL du RabbitMQ (dev: localhost:5672, prod: service name)
        var rabbitMqHost = builder.Configuration["RabbitMQ:Host"] ?? "localhost";
        var rabbitMqPort = ushort.Parse(builder.Configuration["RabbitMQ:Port"] ?? "5672");
        
        cfg.Host(rabbitMqHost, rabbitMqPort, "/", h =>
        {
            h.Username("admin");
            h.Password("admin");
        });

        // Configure les endpoints pour l'auto-wiring des consumers
        cfg.ConfigureEndpoints(context);
    });

});


var app = builder.Build();

app.MapControllers();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DungeonCrawler Quest Service eval");
    });
}

app.UseHttpsRedirection();

app.UseCors("cors");

app.Run();
