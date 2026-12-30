using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs;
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

        public async Task<(List<Contact> Items, int TotalCount)> GetAllAsync(
            Guid companyId,
            int pageNumber,
            int pageSize,
            string? search = null,
            CancellationToken cancellationToken = default)
        {
            var query = context.Contacts
                .Where(c => c.CompanyId == companyId &&
                !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(c =>
                    c.FirstName.Contains(search) ||
                    c.LastName.Contains(search) ||
                    (c.Email != null && c.Email.Contains(search)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);

            //return await context.Contacts
            //    .Where(c =>
            //        c.CompanyId == companyId &&
            //        !c.IsDeleted)
            //    .OrderByDescending(c => c.CreatedAtUtc)
            //    .ToListAsync(cancellationToken);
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


        public async Task<List<ContactSearchResult>> SearchContactsAsync(
            Guid companyId,
            string searchTerm,
            int count = 5,
            CancellationToken cancellationToken = default)
        {
            var query = context.Contacts
                .Where(c =>
                    c.CompanyId == companyId &&
                    !c.IsDeleted);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(c =>
                    c.FirstName.Contains(searchTerm) ||
                    c.LastName.Contains(searchTerm) ||
                    (c.Email != null && c.Email.Contains(searchTerm)));
            }

            return await query
                .OrderBy(c => c.FirstName)
                .ThenBy(c => c.LastName)
                .Take(count)
                .Select(c => new ContactSearchResult
                {
                    Id = c.Id,
                    Name = c.FirstName + " " + c.LastName,
                    Email = c.Email
                })
                .ToListAsync(cancellationToken);
        }
    }
}
