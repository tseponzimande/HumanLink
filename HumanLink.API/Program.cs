var builder = WebApplication.CreateBuilder(args);

#region Controllers
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(x => x.ErrorMessage))
                .ToList();

            return new BadRequestObjectResult(
                ApiResponse<object>.FailureResponse(ErrorMessages.ValidationFailed, errors));
        };
    });

builder.Services.AddOpenApi();

#endregion

#region Layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

#endregion

#region JWT authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

#endregion

#region CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

#endregion

#region Health checks
builder.Services.AddHealthChecks();

#endregion
var app = builder.Build();

#region Roles + admin user
await DbSeeder.SeedAsync(app.Services);

#endregion

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "HumanLink API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
