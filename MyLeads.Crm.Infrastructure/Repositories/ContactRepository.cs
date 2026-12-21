using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using MyLeads.Crm.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Infrastructure.Repositories
{
    public class ContactRepository(
        AppDbContext context): IContactRepository
    {
        public async Task<Contact?> GetByIdAsync(
         Guid contactId,
         Guid companyId,
         CancellationToken cancellationToken = default)
        {
            return await context.Contacts
                .FirstOrDefaultAsync(c =>
                    c.Id == contactId &&
                    c.CompanyId == companyId &&
                    !c.IsDeleted,
                    cancellationToken);
        }

        public async Task AddAsync(
            Contact contact,
            CancellationToken cancellationToken = default)
        {
            await context.Contacts.AddAsync(contact, cancellationToken);
        }

        public async Task<List<Contact>> GetAllAsync(
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Contacts
                .Where(c =>
                    c.CompanyId == companyId &&
                    !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAtUtc)
                .ToListAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<Contact?> GetByEmailAsync(
            string email,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            return await context.Contacts
                .FirstOrDefaultAsync(c =>
                    c.Email == email &&
                    c.CompanyId == companyId &&
                    !c.IsDeleted,
                    cancellationToken);
        }
    }
}
