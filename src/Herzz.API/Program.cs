using System.Text.Json.Serialization;
using Herzz.API;
using Herzz.Model.Options;
using Herzz.Services.Appointments;
using Herzz.Services.AppointmentStatuses;
using Herzz.Services.Auth;
using Herzz.Services.Blacklist;
using Herzz.Services.CancellationReasons;
using Herzz.Services.Cities;
using Herzz.Services.Clients;
using Herzz.Services.Database;
using Herzz.Services.Employees;
using Herzz.Services.Images;
using Herzz.Services.Jobs;
using Herzz.Services.Loyalty;
using Herzz.Services.Messaging;
using Herzz.Services.Notifications;
using Herzz.Services.Payments;
using Herzz.Services.Recommendations;
using Herzz.Services.Reports;
using Herzz.Services.Reviews;
using Herzz.Services.SalonServices;
using Herzz.Services.Schedule;
using Herzz.Services.Seed;
using Herzz.Services.ServiceCategories;
using Herzz.Services.Users;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<HerzzDbContext>((services, options) => options
    .UseSqlServer(builder.Configuration.GetConnectionString("Default"))
    .AddInterceptors(services.GetRequiredService<NotificationPushInterceptor>()));
builder.Services.Configure<SeedOptions>(builder.Configuration.GetSection(SeedOptions.SectionName));
builder.Services.AddOptions<RabbitMqOptions>()
    .BindConfiguration(RabbitMqOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<StripeOptions>()
    .BindConfiguration(StripeOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddJwtAuthentication();
builder.Services.AddSwaggerWithJwt();
builder.Services.AddSignalR();
builder.Services.AddHttpClient<StripeGateway>();
builder.Services.AddHealthChecks().AddDbContextCheck<HerzzDbContext>();

builder.Services.AddSingleton<IEmailPublisher, RabbitMqEmailPublisher>();
builder.Services.AddSingleton<IUserIdProvider, TokenUserIdProvider>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddScoped<AbsenceService>();
builder.Services.AddScoped<AppointmentNotifier>();
builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<AppointmentStatusService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AvailabilityService>();
builder.Services.AddScoped<BlacklistService>();
builder.Services.AddScoped<CancellationReasonService>();
builder.Services.AddScoped<CityService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<CurrentUser>();
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddScoped<EmployeeHoursService>();
builder.Services.AddScoped<EmployeeManagementService>();
builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<LoyaltyService>();
builder.Services.AddScoped<NotificationPushInterceptor>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<PaymentProcessor>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<RecommendationService>();
builder.Services.AddScoped<ReminderService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<SalonHoursService>();
builder.Services.AddScoped<SalonServiceService>();
builder.Services.AddScoped<ScheduleLock>();
builder.Services.AddScoped<ServiceCategoryService>();
builder.Services.AddScoped<TokenRevocationService>();
builder.Services.AddScoped<UserValidator>();

builder.Services.AddHostedService<PaymentSyncJob>();
builder.Services.AddHostedService<ReminderJob>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<HerzzDbContext>().Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedAsync();
}

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>(NotificationHub.Path);
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
