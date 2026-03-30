using MassTransit;
using MongoDB.Driver;
using MongoDB.Entities;
using Polly;
using Polly.Extensions.Http;
using SearchService.Consumers;
using SearchService.Data;
using SearchService.Extensions;
using SearchService.HttpClients;
using SearchService.Models;
using System.Net;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient<AuctionServiceHttpClient>()
        .AddPolicyHandler(HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => msg.StatusCode == HttpStatusCode.NotFound)
        .WaitAndRetryForeverAsync(_ => TimeSpan.FromSeconds(3)));

builder.Services.AddAutoMapper(config => { }, Assembly.GetExecutingAssembly());
builder.Services.AddMassTransit(opt =>
{
    opt.AddConsumersFromNamespaceContaining<AuctionCreatedConsumer>();
    opt.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("search"));

    opt.UsingRabbitMq((context, config) =>
    {
        config.ReceiveEndpoint("search-auction-created", c =>
        {
            c.UseMessageRetry(b => b.Interval(1, 1));
            c.ConfigureConsumer<AuctionCreatedConsumer>(context);
        });

        config.ConfigureEndpoints(context);
        config.Host(builder.Configuration["Rabbitmq:Host"] ,"/", c =>
        {
            c.Username(builder.Configuration["Rabbitmq:UserName"]);
            c.Password(builder.Configuration["Rabbitmq:Password"]);
        });
    });
});

builder.Services
    .AddScoped<DbContextInitializer>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Lifetime.ApplicationStarted.Register(async () =>
{
    try
    {
        await app.InitializeDbAsync();
    }
    catch(Exception ex)
    {
        Console.WriteLine("Db Initialization Failed.");
    }
});

app.Run();
