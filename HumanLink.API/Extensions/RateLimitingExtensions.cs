namespace HumanLink.API.Extensions
{
    public static class RateLimitPolicies
    {
        public const string SightingSubmission = "SightingSubmission";
    }

    public static class RateLimitingExtensions
    {
        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        public static IServiceCollection AddApiRateLimiting(this IServiceCollection services, IConfiguration configuration)
        {
            int anonymousPerHour = configuration.GetValue<int>("RateLimiting:SightingAnonymousPerHour", 5);
            int userPerHour = configuration.GetValue<int>("RateLimiting:SightingUserPerHour", 20);

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.OnRejected = async (context, cancellationToken) =>
                {
                    TimeSpan retryAfter;
                    if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out retryAfter))
                    {
                        context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
                    }

                    context.HttpContext.Response.ContentType = "application/json";

                    ApiResponse<object> response = ApiResponse<object>.FailureResponse(ErrorMessages.TooManyRequests);
                    string json = JsonSerializer.Serialize(response, JsonOptions);
                    await context.HttpContext.Response.WriteAsync(json, cancellationToken);
                };

                options.AddPolicy(RateLimitPolicies.SightingSubmission, httpContext =>
                {
                    Claim? userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);

                    if (userIdClaim != null)
                    {
                        return RateLimitPartition.GetFixedWindowLimiter("user:" + userIdClaim.Value, key => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = userPerHour,
                            Window = TimeSpan.FromHours(1),
                            QueueLimit = 0
                        });
                    }

                    string ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                    return RateLimitPartition.GetFixedWindowLimiter("ip:" + ipAddress, key => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = anonymousPerHour,
                        Window = TimeSpan.FromHours(1),
                        QueueLimit = 0
                    });
                });
            });

            return services;
        }
    }
}