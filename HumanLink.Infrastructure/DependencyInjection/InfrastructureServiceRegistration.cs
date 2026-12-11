namespace HumanLink.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("Database")));

            services.AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.User.RequireUniqueEmail = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;

                options.SignIn.RequireConfirmedEmail = true;
            })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
            services.AddScoped<ITokenService, TokenService>();

            services.Configure<EmailSettings>(configuration.GetSection(EmailSettings.SectionName));
            services.Configure<AppSettings>(configuration.GetSection(AppSettings.SectionName));
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IFileStorageService, LocalFileStorageService>();

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITokenRepository, TokenRepository>();
            services.AddScoped<IMissingPersonCaseRepository, MissingPersonCaseRepository>();
            services.AddScoped<ICasePhotoRepository, CasePhotoRepository>();
            services.AddScoped<ICaseStatusHistoryRepository, CaseStatusHistoryRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}


//namespace HumanLink.Infrastructure.DependencyInjection
//{
//    public static class InfrastructureServiceRegistration
//    {
//        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
//        {
//            services.AddDbContext<ApplicationDbContext>(options =>
//                options.UseSqlServer(configuration.GetConnectionString("Database")));

//            services.AddIdentityCore<User>(options =>
//            {
//                options.Password.RequiredLength = 8;
//                options.Password.RequireDigit = true;
//                options.Password.RequireUppercase = true;
//                options.Password.RequireLowercase = true;
//                options.Password.RequireNonAlphanumeric = false;
//                options.User.RequireUniqueEmail = true;
//                options.Lockout.MaxFailedAccessAttempts = 5;
//                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
//                options.Lockout.AllowedForNewUsers = true;

//                options.SignIn.RequireConfirmedEmail = true;
//            })
//                .AddRoles<IdentityRole<Guid>>()
//                .AddEntityFrameworkStores<ApplicationDbContext>()
//                .AddDefaultTokenProviders();

//            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


//            services.AddScoped<IUserRepository, UserRepository>();

//            services.AddScoped<ITokenRepository, TokenRepository>();

//            services.AddScoped<IMissingPersonCaseRepository, MissingPersonCaseRepository>();

//            services.AddScoped<ICasePhotoRepository, CasePhotoRepository>();

//            services.AddScoped<IUnitOfWork, UnitOfWork>();

//            return services;
//        }
//    }
//}