using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.DTOs.Common;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Contacts.Queries
{
    public class GetAllContacts(
        IContactRepository contactRepository)
    {
        public async Task<PagedResponse<ContactResponse>> ExecuteAsync(
           Guid companyId,
           int pageNumber,
           int pageSize,
           string? search = null,
           CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await contactRepository.GetAllAsync(
                companyId,
                pageNumber,
                pageSize,
                search,
                cancellationToken);

            return new PagedResponse<ContactResponse>
            {
                Items = items.Select(c => new ContactResponse
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Email = c.Email,
                    Phone = c.Phone,
                    JobTitle = c.JobTitle,
                    CreatedAtUtc = c.CreatedAtUtc
                }).ToList(),

                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
