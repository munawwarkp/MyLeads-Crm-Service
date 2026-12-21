using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Interfaces
{
    public interface IContactRepository
    {
        Task<Contact?> GetByIdAsync(
           Guid contactId,
           Guid companyId,
           CancellationToken cancellationToken = default);

        Task AddAsync(
            Contact contact,
            CancellationToken cancellationToken = default);

        Task<List<Contact>> GetAllAsync(
            Guid companyId,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<Contact?> GetByEmailAsync(
            string email,
            Guid companyId,
            CancellationToken cancellationToken = default);
    }
}
