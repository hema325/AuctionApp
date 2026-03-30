using BidService.BackgroundJobs;
using BidService.Consumers;
using BidService.Data;
using BidService.GrpcAuctionService;
using BidService.GrpcClients;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(config => { }, Assembly.GetExecutingAssembly());

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(opt =>
{
    opt.SaveToken = false;
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:key"])),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddMassTransit(opt =>
{
    opt.AddConsumersFromNamespaceContaining<AuctionCreatedConsumer>();
    opt.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("bids"));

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

builder.Services.AddGrpcClient<GrpcAuctionServices.GrpcAuctionServicesClient>(opt =>
{
    opt.Address = new Uri(builder.Configuration["GrpServices:AuctionService"]);
});

builder.Services.AddScoped<GrpcAuctionClientImpl>();
builder.Services.AddScoped<DbContextInitializer>();
builder.Services.AddHostedService<CheckAuctionFinished>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DbContextInitializer>();
    await initializer.InitializeAsync();
}

app.Run();
