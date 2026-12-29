using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class PipelineStageConfig : IEntityTypeConfiguration<PipelineStage>
    {
        public void Configure(EntityTypeBuilder<PipelineStage> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(s => s.Name)
               .IsRequired()
               .HasMaxLength(100);

            builder.Property(s => s.DisplayOrder)
                .IsRequired();

            builder.Property(s => s.Probability)
             .HasPrecision(5, 2);

            builder.HasIndex(s => new
            {
                s.PipelineId,
                s.DisplayOrder
            });

            builder.ToTable(table =>
            {
                table.HasCheckConstraint(
                    "CK_PipelineStages_Probability",
                    "[Probability] IS NULL OR ([Probability] >= 0 AND [Probability] <= 100)");

                table.HasCheckConstraint(
                    "CK_PipelineStages_DisplayOrder",
                    "[DisplayOrder] >= 0");

            });

            builder.Property(s => s.DealOutcome)
                .HasConversion<string>()
                .HasMaxLength(20);
        }
    }
}
