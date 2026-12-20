using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Contacts.Queries
{
    public class GetAllContacts(
        IContactRepository contactRepository)
    {
        public async Task<List<ContactResponse>> ExecuteAsync(
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            var contacts = await contactRepository.GetAllAsync(
                companyId,
                cancellationToken);

            return contacts.Select(c => new ContactResponse
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                JobTitle = c.JobTitle,
                CreatedAtUtc = c.CreatedAtUtc
            }).ToList();
        }
    }
}
