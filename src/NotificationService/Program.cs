using NotificationService.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/", () => "Notification service is running.");
app.MapHub<TripNotificationHub>("/hubs/trips");

app.Run();
