using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class NoteRepository(
        AppDbContext context): INoteRepository
    {
        public async Task AddAsync(
          Note note,
          CancellationToken cancellationToken = default)
        {
            await context.Notes.AddAsync(note, cancellationToken);
        }

        public async Task<Note?> GetByIdAsync(
          Guid noteId,
          Guid companyId,
          CancellationToken cancellationToken = default)
        {
            return await context.Notes
                .FirstOrDefaultAsync(n =>
                    n.Id == noteId &&
                    n.CompanyId == companyId &&
                    !n.IsDeleted,
                    cancellationToken);
        }

        public async Task<(List<Note> Items, int TotalCount)> GetAllAsync(
             Guid companyId,
             Guid? leadId,
             Guid? contactId,
             Guid? dealId,
             int pageNumber,
             int pageSize,
         CancellationToken cancellationToken = default)
        {
            var query = context.Notes
                .Where(n =>
                    n.CompanyId == companyId &&
                    !n.IsDeleted);

            if (leadId.HasValue)
                query = query.Where(n => n.LeadId == leadId.Value);

            if (contactId.HasValue)
                query = query.Where(n => n.ContactId == contactId.Value);

            if (dealId.HasValue)
                query = query.Where(n => n.DealId == dealId.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(n => n.CreatedAtUtc)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task SaveChangesAsync(
         CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
