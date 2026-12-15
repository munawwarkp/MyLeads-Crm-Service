using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class LeadConfig : IEntityTypeConfiguration<Lead>
    {
        public void Configure(EntityTypeBuilder<Lead> builder)
        {
            builder.HasKey(l => l.Id);

            builder.HasAlternateKey(s => new { s.Id, s.PipelineId });

            builder.Property(l => l.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(l => l.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(l => l.Pipeline)
                .WithMany()
                .HasForeignKey(l => l.PipelineId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(l => l.PipelineStage)
             .WithMany()
             .HasForeignKey(l => new { l.PipelineStageId, l.PipelineId })
             .HasPrincipalKey(s => new { s.Id, s.PipelineId })
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(l => new { l.CompanyId, l.PipelineId });
            builder.HasIndex(l => new { l.CompanyId, l.PipelineStageId });
        }
    }
}
