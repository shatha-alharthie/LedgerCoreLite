using LedgerCoreLite.API.Extensions;
using LedgerCoreLite.API.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Register Services
builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddApplicationRateLimiting();
builder.Services.AddSwaggerDocumentation();

var app = builder.Build();

// Middleware Pipeline
app.UseMiddleware<ApiErrors>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();