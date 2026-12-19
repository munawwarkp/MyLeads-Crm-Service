using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class DealStageHistoryConfig : IEntityTypeConfiguration<DealStageHistory>
    {
        public void Configure(EntityTypeBuilder<DealStageHistory> builder)
        {
            builder.HasKey(ds => ds.Id);

            builder.HasOne(ds => ds.Deal)
                .WithMany()
                .HasForeignKey(ds => ds.DealId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<PipelineStage>()
               .WithMany()
               .HasForeignKey(h => h.PreviousStageId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<PipelineStage>()
               .WithMany()
               .HasForeignKey(h => h.NewStageId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.Property(h => h.ChangedAtUtc)
               .IsRequired();

            //later add index

            //builder.HasIndex(h => new
            //{
            //    h.CompanyId,
            //    h.DealId,
            //    h.ChangedAtUtc
            //});
        }
    }
}
