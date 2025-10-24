using ConfigDemo.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Register the MySettings section using the Options pattern
builder.Services.Configure<MySettings>(
    builder.Configuration.GetSection("MySettings")
);

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseAuthorization();

app.MapControllers();

app.Run();
