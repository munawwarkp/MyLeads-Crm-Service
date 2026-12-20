using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Contacts.Commands
{
    public class CreateContact(
        IContactRepository contactRepository)
    {
        public async Task<ContactResponse> ExecuteAsync(
            CreateContactRequest request,
            Guid companyId,
            CancellationToken cancellationToken = default)
        {
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (companyId == Guid.Empty)
                throw new ArgumentException("Invalid Company ID.");

            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(request.LastName))
                throw new ArgumentException("Last name is required.");

            var contact = new Contact
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email?.Trim(),
                Phone = request.Phone?.Trim(),
                JobTitle = request.JobTitle?.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };

            await contactRepository.AddAsync(contact, cancellationToken);

            await contactRepository.SaveChangesAsync(cancellationToken);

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
