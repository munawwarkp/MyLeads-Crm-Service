using MyLeads.Crm.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyLeads.Crm.Application.Features.Notes.Commands
{
    public class DeleteNote(
        INoteRepository noteRepository)
    {
        public async Task ExecuteAsync(
           Guid noteId,
           Guid companyId,
           CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("Valid companyId is required.");

            var note = await noteRepository.GetByIdAsync(
                noteId,
                companyId,
                cancellationToken);

            if (note == null)
                throw new KeyNotFoundException("Note not found.");

            note.IsDeleted = true;
            note.DeletedAtUtc = DateTime.UtcNow;

            await noteRepository.SaveChangesAsync(cancellationToken);
        }
    }
}
