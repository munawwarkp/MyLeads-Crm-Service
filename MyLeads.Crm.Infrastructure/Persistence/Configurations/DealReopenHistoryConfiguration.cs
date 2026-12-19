using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class DealReopenHistoryConfiguration : IEntityTypeConfiguration<DealReopenHistory>
    {
        public void Configure(EntityTypeBuilder<DealReopenHistory> builder)
        {
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Reason)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(h => h.Notes)
                .HasMaxLength(1000);

            builder.Property(h => h.ReopenedAtUtc)
                .IsRequired();

            builder.HasOne(h => h.Deal)
               .WithMany()
               .HasForeignKey(h => h.DealId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<PipelineStage>()
               .WithMany()
               .HasForeignKey(h => h.PreviousStageId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<PipelineStage>()
                .WithMany()
                .HasForeignKey(h => h.NewStageId)
                .OnDelete(DeleteBehavior.Restrict);

            //index later add

            //builder.HasIndex(h => new
            //{
            //    h.CompanyId,
            //    h.DealId,
            //    h.ReopenedAtUtc
            //});
        }
    }
}
