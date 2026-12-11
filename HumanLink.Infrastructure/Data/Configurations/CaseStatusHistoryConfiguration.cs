namespace HumanLink.Infrastructure.Data.Configurations
{
    public class CaseStatusHistoryConfiguration : IEntityTypeConfiguration<CaseStatusHistory>
    {
        public void Configure(EntityTypeBuilder<CaseStatusHistory> builder)
        {
            builder.HasKey(h => h.Id);
            builder.Property(h => h.FromStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(h => h.ToStatus)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(h => h.Note).HasMaxLength(1000);

            builder.HasOne(h => h.MissingPersonCase)
                .WithMany()
                .HasForeignKey(h => h.MissingPersonCaseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(h => h.MissingPersonCaseId);
        }
    }
}
