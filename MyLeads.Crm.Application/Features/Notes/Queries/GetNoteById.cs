using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notes.Queries
{
    public class GetNoteById(
        INoteRepository noteRepository)
    {
        public async Task<NoteResponse> ExecuteAsync(
           Guid noteId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            var note = await noteRepository.GetByIdAsync(
               noteId,
               companyId,
               cancellationToken);

            if (note == null)
                throw new KeyNotFoundException("Note not found.");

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
