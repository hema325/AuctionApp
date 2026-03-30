using DotNetEnv;
using MassTransit;
using NotificationService.Hubs;
using System.Reflection;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSignalR();

builder.Services.AddMassTransit(opt =>
{
    opt.AddConsumers(Assembly.GetExecutingAssembly());
    opt.SetKebabCaseEndpointNameFormatter();
    opt.UsingRabbitMq((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
        cfg.Host(builder.Configuration["Rabbitmq:Host"], "/", c =>
        {
            c.Username(builder.Configuration["Rabbitmq:UserName"]);
            c.Password(builder.Configuration["Rabbitmq:Password"]);
        });
    });
});

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p =>
    {
        p.AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .WithOrigins(builder.Configuration["ClientApp"]);
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseCors();

app.UseHttpsRedirection();

app.MapHub<NotificationHub>("/hubs/notification");

app.Run();
