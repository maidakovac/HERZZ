using Herzz.Model.Options;
using Herzz.Worker;
using Herzz.Worker.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddOptions<RabbitMqOptions>()
    .BindConfiguration(RabbitMqOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<SmtpOptions>()
    .BindConfiguration(SmtpOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddSingleton<EmailSender>();
builder.Services.AddHostedService<EmailConsumer>();

await builder.Build().RunAsync();
