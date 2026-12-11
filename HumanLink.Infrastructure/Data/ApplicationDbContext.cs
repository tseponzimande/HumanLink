namespace HumanLink.Infrastructure.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService)
        : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
    {
        #region Configure Tables

        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
        public DbSet<MissingPersonCase> MissingPersonCases { get; set; } = null!;
        public DbSet<CasePhoto> CasePhotos { get; set; } = null!;
        public DbSet<CaseStatusHistory> CaseStatusHistories { get; set; } = null!;

        #endregion

        #region Model configuration

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            ApplySoftDeleteFilter(modelBuilder);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            configurationBuilder.Properties<Enum>().HaveConversion<string>();

            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
            configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
        }

        private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (entityType.BaseType != null || !typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                    continue;

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var isDeleted = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var body = Expression.Equal(isDeleted, Expression.Constant(false));
                var filter = Expression.Lambda(body, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }

        #endregion

        #region Saving

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditInfo();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditInfo()
        {
            var now = DateTime.UtcNow;
            var userId = currentUserService.UserId;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        entry.Entity.CreatedBy ??= userId;
                        break;

                    case EntityState.Modified:
                        entry.Property(e => e.CreatedAt).IsModified = false;
                        entry.Property(e => e.CreatedBy).IsModified = false;
                        entry.Entity.UpdatedAt = now;
                        entry.Entity.UpdatedBy = userId;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAt = now;
                        entry.Entity.UpdatedAt = now;
                        entry.Entity.UpdatedBy = userId;
                        break;
                }
            }

            foreach (var entry in ChangeTracker.Entries<User>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Property(u => u.CreatedAt).IsModified = false;
                    entry.Entity.UpdatedAt = now;
                }
            }
        }

        #endregion
    }
}


//namespace HumanLink.Infrastructure.Data
//{
//    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ICurrentUserService currentUserService)
//        : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options)
//    {
//        #region Configure Tables

//        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
//        public DbSet<MissingPersonCase> MissingPersonCases { get; set; } = null!;
//        public DbSet<CasePhoto> CasePhotos { get; set; } = null!;


//        #endregion

//        #region Model configuration

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

//            ApplySoftDeleteFilter(modelBuilder);
//        }

//        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
//        {
//            configurationBuilder.Properties<Enum>().HaveConversion<string>();
//            configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
//            configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
//        }

//        private static void ApplySoftDeleteFilter(ModelBuilder modelBuilder)
//        {
//            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
//            {
//                if (entityType.BaseType != null || !typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
//                    continue;

//                var parameter = Expression.Parameter(entityType.ClrType, "e");
//                var isDeleted = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
//                var body = Expression.Equal(isDeleted, Expression.Constant(false));
//                var filter = Expression.Lambda(body, parameter);

//                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
//            }
//        }

//        #endregion

//        #region Saving

//        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
//        {
//            ApplyAuditInfo();
//            return base.SaveChangesAsync(cancellationToken);
//        }

//        private void ApplyAuditInfo()
//        {
//            var now = DateTime.UtcNow;
//            var userId = currentUserService.UserId;

//            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
//            {
//                switch (entry.State)
//                {
//                    case EntityState.Added:
//                        entry.Entity.CreatedAt = now;
//                        entry.Entity.CreatedBy ??= userId;
//                        break;

//                    case EntityState.Modified:
//                        entry.Property(e => e.CreatedAt).IsModified = false;
//                        entry.Property(e => e.CreatedBy).IsModified = false;
//                        entry.Entity.UpdatedAt = now;
//                        entry.Entity.UpdatedBy = userId;
//                        break;

//                    case EntityState.Deleted:
//                        entry.State = EntityState.Modified;
//                        entry.Entity.IsDeleted = true;
//                        entry.Entity.DeletedAt = now;
//                        entry.Entity.UpdatedAt = now;
//                        entry.Entity.UpdatedBy = userId;
//                        break;
//                }
//            }

//            foreach (var entry in ChangeTracker.Entries<User>())
//            {
//                if (entry.State == EntityState.Added)
//                {
//                    entry.Entity.CreatedAt = now;
//                }
//                else if (entry.State == EntityState.Modified)
//                {
//                    entry.Property(u => u.CreatedAt).IsModified = false;
//                    entry.Entity.UpdatedAt = now;
//                }
//            }
//        }

//        #endregion
//    }
//}