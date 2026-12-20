using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Email)
                .HasMaxLength(255);

            builder.Property(c => c.JobTitle)
               .HasMaxLength(150);

            builder.Property(c => c.CreatedAtUtc)
                .IsRequired();

            //index later add- query performance - check

            //builder.HasIndex(c => new { c.CompanyId, c.Email });

            //builder.HasIndex(c => new { c.CompanyId, c.IsDeleted });
        }
    }
}
