using Microsoft.EntityFrameworkCore;
using Apex.Catering.data;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("MenuDbContext") ?? throw new InvalidOperationException("Connection string 'MenuDbContext' not found.");

// Add services to the container.

builder.Services.AddControllers();  // Register controllers with the framework
builder.Services.AddOpenApi();      // Register OpenAPI/Swagger services

builder.Services.AddDbContext<MenuDbContext>();
builder.Services.AddScoped<DbTestDataInitializer>();

var app = builder.Build();

void AddTestData(IHost app)
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var initializer = services.GetRequiredService<DbTestDataInitializer>();
        initializer.Initialize();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    AddTestData(app);
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Caterting.Api v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();



