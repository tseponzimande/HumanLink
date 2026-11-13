var builder = WebApplication.CreateBuilder(args);

#region Controllers + make validation errors use our ApiResponse shape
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

builder.Services.AddDataProtection();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

#endregion

#region CORS (so Angular on localhost:4200 can call the API)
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

#region Must be first so it catches errors from everything after it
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

#endregion

app.UseHttpsRedirection();

app.UseCors("AllowAngular");

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Redirect("/swagger"));
app.Run();