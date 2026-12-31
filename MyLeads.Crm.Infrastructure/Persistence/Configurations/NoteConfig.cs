using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence.Configurations
{
    public class NoteConfig : IEntityTypeConfiguration<Note>
    {
        public void Configure(EntityTypeBuilder<Note> builder)
        {
            builder.HasKey(n => n.Id);

            builder.Property(n => n.Title)
                 .HasMaxLength(200);

            builder.Property(n => n.Content)
                .IsRequired()
                .HasMaxLength(10000);

            builder.HasOne(n => n.Lead)
             .WithMany()
             .HasForeignKey(n => n.LeadId)
             .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Contact)
                .WithMany()
                .HasForeignKey(n => n.ContactId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(n => n.Deal)
                .WithMany()
                .HasForeignKey(n => n.DealId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
