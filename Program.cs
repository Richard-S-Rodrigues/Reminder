using Reminder.Messaging;
using Reminder.Services;
using Reminder.Workers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<RabbitMqSettings>(builder.Configuration.GetSection("RabbitMQ"));
builder.Services.AddSingleton<RabbitMqConnection>();
builder.Services.AddSingleton<ReminderPublisher>();
builder.Services.AddSingleton<WhatsAppService>();
builder.Services.AddSingleton<ReminderConsumer>();
builder.Services.AddHostedService<ReminderWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapPost("/reminders", (Reminder.Models.Reminder reminder,  ReminderPublisher publisher) =>
{
    publisher.Publish(reminder);
    return Results.Ok(new { message = "Reminder scheduled", reminder });
})
.WithName("Reminders")
.WithOpenApi();

app.Run();