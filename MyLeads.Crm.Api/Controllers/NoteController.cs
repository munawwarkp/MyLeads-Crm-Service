using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Notes.Commands;
using MyLeads.Crm.Application.Features.Notes.Queries;
using MyLeads.Crm.Domain.Entities;
using System.Security.Claims;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NoteController(
        CreateNote createNote,
        GetNoteById getNoteById,
        GetNotes getNotes,
        UpdateNote updateNote,
        DeleteNote deleteNote) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
            CreateNoteRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await createNote.ExecuteAsync(
                       request,
                       companyId,
                       cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new {message = ex.Message});
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await getNoteById.ExecuteAsync(
                    id,
                    companyId,
                    cancellationToken);

                return Ok(result);
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? leadId,
            [FromQuery] Guid? contactId,
            [FromQuery] Guid? dealId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await getNotes.ExecuteAsync(
                      companyId,
                      leadId,
                      contactId,
                      dealId,
                      pageNumber,
                      pageSize,
                      cancellationToken);

                return Ok(result);
            }
            catch(KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new {message = ex.Message});
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateNoteRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await updateNote.ExecuteAsync(
                    id,
                    companyId,
                    request,
                    cancellationToken);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }


        [HttpDelete("{noteId:guid}")]
        public async Task<IActionResult> Delete(
            Guid noteId,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                await deleteNote.ExecuteAsync(
                    noteId,
                    companyId,
                    cancellationToken);

                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }






        private (Guid CompanyId, Guid UserId) GetCurrentUserContext()
        {

            var companyIdClaim = User.FindFirst("CompanyId")?.Value;

            var userIdClaim = User.FindFirst("sub")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (companyIdClaim == null)
                throw new UnauthorizedAccessException("CompanyId claim is missing.");

            if (userIdClaim == null)
                throw new UnauthorizedAccessException("UserId claim is missing.");

            var companyId = Guid.Parse(companyIdClaim);
            var userId = Guid.Parse(userIdClaim);

            return (companyId, userId);
        }

    }
}
