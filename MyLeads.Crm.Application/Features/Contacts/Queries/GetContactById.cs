using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Contacts.Queries
{
    public class GetContactById(
        IContactRepository contactRepository)
    {
        public async Task<ContactResponse?> ExecuteAsync(
           Guid contactId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            var contact = await contactRepository.GetByIdAsync(
                contactId,
                companyId,
                cancellationToken);

            if (contact is null)
                return null;

            return new ContactResponse
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone,
                JobTitle = contact.JobTitle,
                CreatedAtUtc = contact.CreatedAtUtc
            };
        }
    }
}
