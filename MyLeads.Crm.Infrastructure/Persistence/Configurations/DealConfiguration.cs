using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class DealConfiguration : IEntityTypeConfiguration<Deal>
    {
        public void Configure(EntityTypeBuilder<Deal> builder)
        {
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Name)
               .IsRequired()
               .HasMaxLength(200);

            builder.Property(d => d.Description)
                .HasMaxLength(2000);

            builder.Property(d => d.Amount)
               .HasPrecision(18, 2);

            builder.Property(d => d.ExpectedCloseDate);

            builder.HasOne(d => d.Pipeline)
                .WithMany()
                .HasForeignKey(d => d.PipelineId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.PipelineStage)
              .WithMany()
              .HasForeignKey(d => new { d.PipelineStageId, d.PipelineId })
              .HasPrincipalKey(s => new { s.Id, s.PipelineId })
              .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.Contact)
                .WithMany()
                .HasForeignKey(d => d.ContactId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
