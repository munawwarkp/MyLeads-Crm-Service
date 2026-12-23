using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n => n.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(n => n.Message)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(n => n.CreatedAtUtc)
                .IsRequired();

            //index later add

            //builder.HasIndex(n => new
            //{
            //    n.CompanyId,
            //    n.UserId,
            //    n.IsRead,
            //    n.CreatedAtUtc
            //});

            //builder.HasIndex(n => n.ActivityId);
        }
    }
}
