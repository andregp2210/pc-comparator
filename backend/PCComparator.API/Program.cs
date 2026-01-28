using AspNetCoreRateLimit;
using PCComparator.API;
using PCComparator.API.Middleware;
using PCComparator.Application;
using PCComparator.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add layer services
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddApiServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

// Security Headers Middleware
app.UseMiddleware<SecurityHeadersMiddleware>();

// CORS
app.UseCors("AllowFrontend");

// Rate Limiting
app.UseIpRateLimiting();

// Enable Swagger in all environments (for Docker deployment)
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PC Comparator API v1");
    options.RoutePrefix = "swagger";
});

// Only redirect to HTTPS in production with proper HTTPS setup
// Disabled for Docker deployment without HTTPS
// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
