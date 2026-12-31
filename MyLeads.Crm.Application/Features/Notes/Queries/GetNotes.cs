using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.DTOs.Common;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notes.Queries
{
    public class GetNotes(
        INoteRepository noteRepository,
        ILeadRepository leadRepository,
        IDealRepository dealRepository,
        IContactRepository contactRepository)
    {
        public async Task<PagedResponse<NoteResponse>> ExecuteAsync(
            Guid companyId,
            Guid? leadId,
            Guid? contactId,
            Guid? dealId,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Valid companyId is required.");

            var parentCount =
                (leadId.HasValue ? 1 : 0) +
                (contactId.HasValue ? 1 : 0) +
                (dealId.HasValue ? 1 : 0);

            if (parentCount != 1)
                throw new ArgumentException(
                    "Provide exactly one LeadId, ContactId, or DealId.");

            if (pageNumber < 1)
                throw new ArgumentException("Page number must be at least 1.");

            if (leadId.HasValue &&
              await leadRepository.GetByIdAsync(
                  leadId.Value, companyId, cancellationToken) == null)
                throw new KeyNotFoundException("Lead not found.");

            if (contactId.HasValue &&
                await contactRepository.GetByIdAsync(
                    contactId.Value, companyId, cancellationToken) == null)
                throw new KeyNotFoundException("Contact not found.");

            if (dealId.HasValue &&
                await dealRepository.GetByIdAsync(
                    dealId.Value, companyId, cancellationToken) == null)
                throw new KeyNotFoundException("Deal not found.");

            var (items, totalCount) = await noteRepository.GetAllAsync(
                companyId,
                leadId,
                contactId,
                dealId,
                pageNumber,
                pageSize,
                cancellationToken);

            return new PagedResponse<NoteResponse>
            {
                Items = items.Select(n => new NoteResponse
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    LeadId = n.LeadId,
                    ContactId = n.ContactId,
                    DealId = n.DealId,
                    CreatedAtUtc = n.CreatedAtUtc,
                    UpdatedAtUtc = n.UpdatedAtUtc
                }).ToList(),

                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
