using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Features.Pipelines.Commands;
using MyLeads.Crm.Application.Features.Pipelines.Queries;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Infrastructure.Persistence;
using MyLeads.Crm.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var serviceName = builder.Configuration.GetSection("Service:Name").Value;

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<IDefaultPipelineService, DefaultPipelineService>();
builder.Services.AddScoped<CreatePipeline>();
builder.Services.AddScoped<IPipelineRepository, PipelineRepository>();
builder.Services.AddScoped<GetPipelines>();
builder.Services.AddScoped<GetPipelineById>();
builder.Services.AddScoped<UpdatePipeline>();

builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapControllers();
app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Service = serviceName,
        Status = "Healthy"
    });
});
app.Run();


