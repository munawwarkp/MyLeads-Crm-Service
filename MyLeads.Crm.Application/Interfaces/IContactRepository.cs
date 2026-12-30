using MyLeads.Crm.Application.DTOs;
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

        Task<(List<Contact> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            int pageNumber,
            int pageSize,
            string? search = null,
            CancellationToken cancellationToken = default);

        Task SaveChangesAsync(
            CancellationToken cancellationToken = default);

        Task<Contact?> GetByEmailAsync(
            string email,
            Guid companyId,
            CancellationToken cancellationToken = default);


        //global search
        Task<List<ContactSearchResult>> SearchContactsAsync(
            Guid companyId,
            string searchTerm,
            int count = 5,
            CancellationToken cancellationToken = default);
    }
}
