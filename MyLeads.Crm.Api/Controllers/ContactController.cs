using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Contacts.Commands;
using MyLeads.Crm.Application.Features.Contacts.Queries;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController(
        CreateContact createContact,
        GetContactById getContactById,
        GetAllContacts getAllContacts,
        UpdateContact updateContact,
        DeleteContact deleteContact) : ControllerBase
    {
        private readonly Guid companyId =
          Guid.Parse("11111111-1111-1111-1111-111111111111");

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateContactRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await createContact.ExecuteAsync(
                   request,
                   companyId,
                   cancellationToken);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = result.Id },
                    result);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await getContactById.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var result = await getAllContacts.ExecuteAsync(
                companyId,
                cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateContactRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await updateContact.ExecuteAsync(
                    id,
                    request,
                    companyId,
                    cancellationToken);

                if (result is null)
                    return NotFound();

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await deleteContact.ExecuteAsync(
                    id,
                    companyId,
                    cancellationToken);

                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
