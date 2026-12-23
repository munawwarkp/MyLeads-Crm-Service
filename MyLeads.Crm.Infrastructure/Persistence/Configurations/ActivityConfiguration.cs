using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class ActivityConfiguration : IEntityTypeConfiguration<Activity>
    {
        public void Configure(EntityTypeBuilder<Activity> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Subject)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(a => a.Description)
                .HasMaxLength(2000);

            builder.Property(a => a.Type)
                .IsRequired();

            builder.Property(a => a.CreatedAtUtc)
                .IsRequired();

            builder.HasOne(a => a.Lead)
                .WithMany()
                .HasForeignKey(a => a.LeadId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Contact)
               .WithMany()
               .HasForeignKey(a => a.ContactId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Deal)
                .WithMany()
                .HasForeignKey(a => a.DealId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.Type)
                .HasConversion<string>()
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.ReminderStatus)
                .HasConversion<string>()
                .HasMaxLength(20);

            //builder.HasIndex(a => new { a.CompanyId, a.DueDateUtc });

            //builder.HasIndex(a => new { a.CompanyId, a.IsCompleted });

            //builder.HasIndex(a => new { a.CompanyId, a.LeadId });

            //builder.HasIndex(a => new { a.CompanyId, a.ContactId });

            //builder.HasIndex(a => new { a.CompanyId, a.DealId });
        }
    }
}
