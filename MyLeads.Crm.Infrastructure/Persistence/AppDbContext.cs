using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Persistence
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pipeline> Pipelines => Set<Pipeline>();
        public DbSet<PipelineStage> PipelineStages => Set<PipelineStage>();
        public DbSet<Lead> Leads => Set<Lead>();
        public DbSet<Deal> Deals => Set<Deal>();
        public DbSet<DealStageHistory> DealStageHistories => Set<DealStageHistory>();
        public DbSet<DealReopenHistory> DealReopenHistories => Set<DealReopenHistory>();
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Activity> Activities => Set<Activity>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Note> Notes => Set<Note>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
