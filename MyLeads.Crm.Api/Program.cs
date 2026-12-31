using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyLeads.Crm.Api.BackgroundJobs;
using MyLeads.Crm.Api.Hubs;
using MyLeads.Crm.Api.Services;
using MyLeads.Crm.Application.Features.Activities.Commands;
using MyLeads.Crm.Application.Features.Activities.Events;
using MyLeads.Crm.Application.Features.Activities.Queries;
using MyLeads.Crm.Application.Features.Contacts.Commands;
using MyLeads.Crm.Application.Features.Contacts.Queries;
using MyLeads.Crm.Application.Features.Dashboard.Queries;
using MyLeads.Crm.Application.Features.Deals.Commands;
using MyLeads.Crm.Application.Features.Deals.Queries;
using MyLeads.Crm.Application.Features.Lead.Commands;
using MyLeads.Crm.Application.Features.Leads.Commands;
using MyLeads.Crm.Application.Features.Leads.Queries;
using MyLeads.Crm.Application.Features.Notes.Commands;
using MyLeads.Crm.Application.Features.Notes.Queries;
using MyLeads.Crm.Application.Features.Notifications.Commands;
using MyLeads.Crm.Application.Features.Notifications.Queries;
using MyLeads.Crm.Application.Features.Pipelines.Commands;
using MyLeads.Crm.Application.Features.Pipelines.Queries;
using MyLeads.Crm.Application.Features.Search.Queries;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Infrastructure.Messaging;
using MyLeads.Crm.Infrastructure.Persistence;
using MyLeads.Crm.Infrastructure.Repositories;
using MyLeads.Crm.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHangfire(configuration =>
{
    configuration
        .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(
            builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddHangfireServer();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
var serviceName = builder.Configuration.GetSection("Service:Name").Value;

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddScoped<GlobalSearch>();

builder.Services.AddScoped<GetDashboardSummary>();
builder.Services.AddScoped<GetLeadsByPipeline>();
builder.Services.AddScoped<GetDealsByOutcome>();
builder.Services.AddScoped<GetUpcomingActivities>();
builder.Services.AddScoped<GetRecentActivities>();

builder.Services.AddScoped<IDefaultPipelineService, DefaultPipelineService>();
builder.Services.AddScoped<CreatePipeline>();
builder.Services.AddScoped<IPipelineRepository, PipelineRepository>();
builder.Services.AddScoped<GetPipelines>();
builder.Services.AddScoped<GetPipelineById>();
builder.Services.AddScoped<UpdatePipeline>();
builder.Services.AddScoped<CreatePipelineStage>();
builder.Services.AddScoped<GetPipelineStages>();
builder.Services.AddScoped<UpdatePipelineStage>();
builder.Services.AddScoped<DeletePipelineStage>();
builder.Services.AddScoped<ReorderPipelineStages>();
builder.Services.AddScoped<DeletePipeline>();

builder.Services.AddScoped<ILeadRepository, LeadRepository>();
builder.Services.AddScoped<CreateLead>();
builder.Services.AddScoped<GetLeadById>();
builder.Services.AddScoped<GetLeads>();
builder.Services.AddScoped<UpdateLead>();
builder.Services.AddScoped<DeleteLead>();
builder.Services.AddScoped<ConvertLead>();
builder.Services.AddScoped<AssignLead>();

builder.Services.AddScoped<IDealRepository, DealRepository>();
builder.Services.AddScoped<CreateDeal>();
builder.Services.AddScoped<GetDealById>();
builder.Services.AddScoped<GetDeals>();
builder.Services.AddScoped<UpdateDeal>();
builder.Services.AddScoped<DeleteDeal>();
builder.Services.AddScoped<GetDealStageHistory>();
builder.Services.AddScoped<ReopenDeal>();
builder.Services.AddScoped<GetDealReopenHistory>();
builder.Services.AddScoped<AssignDeal>();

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
builder.Services.AddScoped<MarkNotificationAsRead>();
builder.Services.AddScoped<GetUnreadNotificationCount>();
builder.Services.AddScoped<INotificationPushService, NotificationPushService>();

builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetSection("RabbitMQ"));
builder.Services.AddScoped<IActivityReminderEventPublisher, RabbitMqActivityReminderEventPublisher>();
builder.Services.AddSingleton<RabbitMqConnectionFactory>();
builder.Services.AddHostedService<ActivityReminderConsumer>();
builder.Services.AddScoped<IReminderJobScheduler, HangfireReminderJobScheduler>();

builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<CreateNote>();
builder.Services.AddScoped<GetNoteById>();
builder.Services.AddScoped<GetNotes>();
builder.Services.AddScoped<UpdateNote>();
builder.Services.AddScoped<DeleteNote>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddSignalR();

var jwtSettings = builder.Configuration.GetSection("Jwt");

var secretKey = Convert.FromBase64String(
    jwtSettings["SecretKey"]!);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(secretKey),

            ValidateLifetime = true
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];

                // Only apply this to requests targeting your SignalR hub
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                    path.StartsWithSegments("/hubs/notifications"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });

//We don't want the ordinary Authentication token to access company-specific CRM resources.
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CompanyAccessOnly", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireClaim("TokenType", "CompanyAccess");

        policy.RequireClaim("CompanyId");
    });

    options.AddPolicy("Leads.ViewAssigned", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");
        policy.RequireClaim("permission", "Leads.ViewAssigned");
    });

    options.AddPolicy("Leads.ViewAll", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");
        policy.RequireClaim("permission", "Leads.ViewAll");
    });

    options.AddPolicy("Leads.Assign", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");
        policy.RequireClaim("permission", "Leads.Assign");
    });

    options.AddPolicy("Deals.ViewAssigned", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");
        policy.RequireClaim("permission", "Deals.ViewAssigned");
    });

    options.AddPolicy("Deals.ViewAll", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");
        policy.RequireClaim("permission", "Deals.ViewAll");
    });

    options.AddPolicy("Deals.Assign", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");
        policy.RequireClaim("permission", "Deals.Assign");
    });

    options.AddPolicy("Leads.Convert", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("TokenType", "CompanyAccess");
        policy.RequireClaim("CompanyId");

        policy.RequireAssertion(context =>
            context.User.HasClaim("permission", "Leads.ViewAll") ||
            context.User.HasClaim("permission", "Leads.ViewAssigned"));
    });
});

builder.Services.AddHttpClient<IIdentityMembershipClient, IdentityMembershipClient>(
    (serviceProvider, client) =>
    {
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();

        var baseUrl = configuration["IdentityService:BaseUrl"];
        var apiKey = configuration["IdentityService:ApiKey"];

        client.BaseAddress = new Uri(baseUrl!);
        client.DefaultRequestHeaders.Add("X-Internal-Api-Key", apiKey);
        client.Timeout = TimeSpan.FromSeconds(10);
    });

var app = builder.Build();

//recurringjob - hangfire

//var recurringJobManager =
//    app.Services.GetRequiredService<IRecurringJobManager>();

//recurringJobManager.AddOrUpdate<ReminderProcessingJob>(
//    "process-activity-reminders",
//    job => job.ExecuteAsync(CancellationToken.None),
//    Cron.Minutely);


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.UseHangfireDashboard();

//exposes the hub at this url
//react frontend will connnect to this endpoint later
app.MapHub<NotificationsHub>("/hubs/notifications");

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Service = serviceName,
        Status = "Healthy"
    });
});
app.Run();


