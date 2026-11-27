namespace HumanLink.Infrastructure.Data.Configurations
{
    public class CasePhotoConfiguration : IEntityTypeConfiguration<CasePhoto>
    {
        public void Configure(EntityTypeBuilder<CasePhoto> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.PhotoUrl)
                .HasMaxLength(500)
                .IsRequired();

            builder.HasOne(p => p.MissingPersonCase)
                .WithMany(c => c.Photos)
                .HasForeignKey(p => p.MissingPersonCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => p.MissingPersonCaseId);
        }
    }
}
