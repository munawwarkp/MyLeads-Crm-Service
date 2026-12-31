using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notes.Commands
{
    public class CreateNote(
        INoteRepository noteRepository,
        ILeadRepository leadRepository,
        IDealRepository dealRepository,
        IContactRepository contactRepository)
    {
        public async Task<NoteResponse> ExecuteAsync(
           CreateNoteRequest request,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Valid companyId is required.");

            if (string.IsNullOrWhiteSpace(request.Content))
                throw new ArgumentException("Note content is required.");

            if (request.Title?.Length > 200)
                throw new ArgumentException("Note title cannot exceed 200 characters.");

            if (request.Content.Length > 10000)
                throw new ArgumentException("Note content cannot exceed 10000 characters.");

            var parentCount =
                (request.LeadId.HasValue ? 1 : 0) +
                (request.ContactId.HasValue ? 1 : 0) +
                (request.DealId.HasValue ? 1 : 0);

            if (parentCount != 1)
                throw new ArgumentException(
                    "A note must be associated with exactly one Lead, Contact, or Deal.");

            if (request.LeadId.HasValue)
            {
                var lead = await leadRepository.GetByIdAsync(
                    request.LeadId.Value,
                    companyId,
                    cancellationToken);

                if (lead == null)
                    throw new KeyNotFoundException("Lead not found.");
            }

            if (request.ContactId.HasValue)
            {
                var contact = await contactRepository.GetByIdAsync(
                    request.ContactId.Value,
                    companyId,
                    cancellationToken);

                if (contact == null)
                    throw new KeyNotFoundException("Contact not found.");
            }

            if (request.DealId.HasValue)
            {
                var deal = await dealRepository.GetByIdAsync(
                    request.DealId.Value,
                    companyId,
                    cancellationToken);

                if (deal == null)
                    throw new KeyNotFoundException("Deal not found.");
            }

            var note = new Note
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                Title = string.IsNullOrWhiteSpace(request.Title)
                   ? null
                   : request.Title.Trim(),
                Content = request.Content.Trim(),
                LeadId = request.LeadId,
                ContactId = request.ContactId,
                DealId = request.DealId,
                CreatedAtUtc = DateTime.UtcNow
            };

            await noteRepository.AddAsync(note, cancellationToken);
            await noteRepository.SaveChangesAsync(cancellationToken);

            return new NoteResponse
            {
                Id = note.Id,
                Title = note.Title,
                Content = note.Content,
                LeadId = note.LeadId,
                ContactId = note.ContactId,
                DealId = note.DealId,
                CreatedAtUtc = note.CreatedAtUtc,
                UpdatedAtUtc = note.UpdatedAtUtc
            };
        }
    }
}
