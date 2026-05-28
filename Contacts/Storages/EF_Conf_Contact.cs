using Contacts.Models;
using Microsoft.EntityFrameworkCore;

namespace Contacts.Storage
{
    public class EF_Conf_Contact : IEntityTypeConfiguration<Contact>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Contact> builder)
        {
            builder.ToTable("Contacts");
            builder.HasKey(c => c.ID);
            builder.Property(c => c.ID).HasColumnName("ID");
            builder.Property(c => c.Name).HasColumnName("Name").IsRequired();
            builder.Property(c => c.MobilePhone).HasColumnName("MobilePhone").IsRequired();
            builder.Property(c => c.JobTitle).HasColumnName("JobTitle").IsRequired();
            builder.Property(c => c.BirthDate)
                .HasColumnName("BirthDate")
                .IsRequired()
                .HasConversion(
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
        }
    }
}
