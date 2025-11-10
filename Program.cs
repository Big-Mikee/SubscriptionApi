using Microsoft.EntityFrameworkCore;
using SubscriptionApi.Data;
using SubscriptionApi.Domain.Entities;
using SubscriptionApi.Services.Implementation;
using SubscriptionApi.Services.Interface;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<AppDbContext>(opt =>
{
    var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
    opt.UseMySql(connStr, ServerVersion.AutoDetect(connStr));
});


// Add services to the container.
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// seed a test service at startup
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Services.Any(s => s.ServiceId == "test-service"))
    {
        context.Services.Add(new Service
        {
            Id = Guid.NewGuid().ToString(),
            ServiceId = "test-service",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123@"),
            TokenExpiryHours = 24
        });

        context.SaveChanges();
        Console.WriteLine("Default Service seeded successfully!");
    }
    else
    {
        Console.WriteLine("Default Service already exists.");
    }
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
