using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Features.Activities.Commands;
using MyLeads.Crm.Application.Features.Activities.Queries;
using MyLeads.Crm.Application.Features.Contacts.Commands;
using MyLeads.Crm.Application.Features.Contacts.Queries;
using MyLeads.Crm.Application.Features.Deals.Commands;
using MyLeads.Crm.Application.Features.Deals.Queries;
using MyLeads.Crm.Application.Features.Lead.Commands;
using MyLeads.Crm.Application.Features.Leads.Commands;
using MyLeads.Crm.Application.Features.Leads.Queries;
using MyLeads.Crm.Application.Features.Notifications.Queries;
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

builder.Services.AddScoped<ILeadRepository, LeadRepository>();
builder.Services.AddScoped<CreateLead>();
builder.Services.AddScoped<GetLeadById>();
builder.Services.AddScoped<GetLeads>();
builder.Services.AddScoped<UpdateLead>();
builder.Services.AddScoped<DeleteLead>();
builder.Services.AddScoped<ConvertLead>();

builder.Services.AddScoped<IDealRepository, DealRepository>();
builder.Services.AddScoped<CreateDeal>();
builder.Services.AddScoped<GetDealById>();
builder.Services.AddScoped<GetDeals>();
builder.Services.AddScoped<UpdateDeal>();
builder.Services.AddScoped<DeleteDeal>();
builder.Services.AddScoped<GetDealStageHistory>();
builder.Services.AddScoped<ReopenDeal>();
builder.Services.AddScoped<GetDealReopenHistory>();

builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<CreateContact>();
builder.Services.AddScoped<GetContactById>();
builder.Services.AddScoped<GetAllContacts>();
builder.Services.AddScoped<UpdateContact>();
builder.Services.AddScoped<DeleteContact>();

builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<CreateActivity>();
builder.Services.AddScoped<GetActivityById>();
builder.Services.AddScoped<GetAllActivities>();
builder.Services.AddScoped<UpdateActivity>();
builder.Services.AddScoped<DeleteActivity>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<GetNotifications>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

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


