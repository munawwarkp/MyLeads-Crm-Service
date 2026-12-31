using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface INoteRepository
    {
        Task AddAsync(
            Note note,
            CancellationToken cancellationToken = default);

        Task<Note?> GetByIdAsync(
            Guid noteId,
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task<(List<Note> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            Guid? leadId,
            Guid? contactId,
            Guid? dealId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
