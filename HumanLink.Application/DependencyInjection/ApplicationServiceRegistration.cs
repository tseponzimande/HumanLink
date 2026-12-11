namespace HumanLink.Application.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(cfg => cfg.AddMaps(typeof(MappingProfile).Assembly));



            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

            services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));

            services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));


            services.AddHttpContextAccessor();


            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.AddScoped<ITokenService, TokenService>();

            services.AddScoped<IEmailService, EmailService>();

            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<IAccountService, AccountService>();

            services.AddScoped<IProfileService, ProfileService>();

            services.AddScoped<IAdminUserService, AdminUserService>();

            services.AddScoped<IMyCaseService, MyCaseService>();

            services.AddScoped<IPublicCaseService, PublicCaseService>();

            services.AddScoped<ICasePhotoService, CasePhotoService>();

            services.AddScoped<ICaseModerationService, CaseModerationService>();

            services.AddScoped<ICaseLifecycleService, CaseLifecycleService>();

            services.AddScoped<ICaseTimelineService, CaseTimelineService>();

            return services;
        }
    }
}