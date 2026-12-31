using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notes.Commands
{
    public class UpdateNote(
        INoteRepository noteRepository)
    {
        public async Task<NoteResponse> ExecuteAsync(
            Guid noteId,
            Guid companyId,
            UpdateNoteRequest request,
            CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Valid companyId is required.");

            if (string.IsNullOrWhiteSpace(request.Content))
                throw new ArgumentException("Note content is required.");

            if (request.Title?.Length > 200)
                throw new ArgumentException(
                    "Note title cannot exceed 200 characters.");

            if (request.Content.Length > 10000)
                throw new ArgumentException(
                    "Note content cannot exceed 10000 characters.");

            var note = await noteRepository.GetByIdAsync(
              noteId,
              companyId,
              cancellationToken);

            if (note == null)
                throw new KeyNotFoundException("Note not found.");

            note.Title = string.IsNullOrWhiteSpace(request.Title)
               ? null
               : request.Title.Trim();

            note.Content = request.Content.Trim();
            note.UpdatedAtUtc = DateTime.UtcNow;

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
