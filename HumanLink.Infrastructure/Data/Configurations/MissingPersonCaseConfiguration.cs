namespace HumanLink.Infrastructure.Data.Configurations
{
    public class MissingPersonCaseConfiguration : IEntityTypeConfiguration<MissingPersonCase>
    {
        public void Configure(EntityTypeBuilder<MissingPersonCase> builder)
        {
            builder.HasKey(c => c.Id);

            #region Case number

            // The database numbers the cases (1, 2, 3...) with an identity column,
            // then builds the case number from it. No race conditions, no extra save.
            builder.Property(c => c.CaseSequence)
                .UseIdentityColumn();

            builder.Property(c => c.CaseNumber)
                .HasMaxLength(20)
                .HasComputedColumnSql(
                    "'HL-' + CAST(YEAR([CreatedAt]) AS varchar(4)) + '-' + RIGHT('000000' + CAST([CaseSequence] AS varchar(10)), 6)",
                    stored: true);

            builder.HasIndex(c => c.CaseNumber).IsUnique();

            #endregion

            #region Person

            builder.Property(c => c.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(c => c.LastName).HasMaxLength(100).IsRequired();
            builder.Property(c => c.Nickname).HasMaxLength(100);

            // Enums are stored as strings (convention in the DbContext), this just limits the column size
            builder.Property(c => c.Gender).HasMaxLength(30).IsRequired();
            builder.Property(c => c.Category).HasMaxLength(30).IsRequired();

            #endregion

            #region Description

            builder.Property(c => c.Build).HasMaxLength(50);
            builder.Property(c => c.HairColour).HasMaxLength(50);
            builder.Property(c => c.EyeColour).HasMaxLength(50);
            builder.Property(c => c.DistinguishingMarks).HasMaxLength(1000);
            builder.Property(c => c.ClothingLastSeen).HasMaxLength(1000);
            builder.Property(c => c.MedicalConditions).HasMaxLength(1000);

            #endregion

            #region Last seen

            builder.Property(c => c.Province).HasMaxLength(100).IsRequired();
            builder.Property(c => c.City).HasMaxLength(100).IsRequired();
            builder.Property(c => c.LastSeenPlace).HasMaxLength(500).IsRequired();
            builder.Property(c => c.Circumstances).HasMaxLength(4000);

            #endregion

            #region Police and contact

            builder.Property(c => c.PoliceCaseNumber).HasMaxLength(50);
            builder.Property(c => c.PoliceStation).HasMaxLength(150);

            builder.Property(c => c.ContactName).HasMaxLength(150).IsRequired();
            builder.Property(c => c.ContactPhone).HasMaxLength(30).IsRequired();
            builder.Property(c => c.ContactEmail).HasMaxLength(256);

            #endregion

            #region Status and review

            builder.Property(c => c.Status).HasMaxLength(30).IsRequired();
            builder.Property(c => c.RejectionReason).HasMaxLength(1000);

            #endregion

            #region Relationships

            // Restrict: users are never hard-deleted, and it avoids multiple cascade paths
            builder.HasOne(c => c.Owner)
                .WithMany()
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            #region Indexes (for the public list and "my cases" queries)

            builder.HasIndex(c => c.Status);
            builder.HasIndex(c => c.OwnerId);
            builder.HasIndex(c => c.LastSeenAt);
            builder.HasIndex(c => new { c.Province, c.City });

            #endregion
        }
    }
}
