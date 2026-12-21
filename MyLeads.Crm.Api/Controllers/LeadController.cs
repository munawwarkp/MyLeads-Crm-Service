using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Lead.Commands;
using MyLeads.Crm.Application.Features.Leads.Commands;
using MyLeads.Crm.Application.Features.Leads.Queries;
using System.ComponentModel.Design;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadController(
        CreateLead createLead,
        GetLeadById getLeadById,
        GetLeads getLeads,
        UpdateLead updateLead,
        DeleteLead deleteLead,
        ConvertLead convertLead) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
           CreateLeadRequest request,
           CancellationToken cancellationToken)
        {
            var companyId = Guid.Parse(
               "11111111-1111-1111-3333-111111111111");

            try
            {
                var result = await createLead.ExecuteAsync(
                  request,
                  companyId,
                  cancellationToken);

                return CreatedAtAction(
                  nameof(GetById),
                  new { id = result.Id },
                  result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });

            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var companyId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

            var result = await getLeadById.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

            if (result is null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] Guid? pipelineId = null,
            [FromQuery] Guid? stageId = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var companyId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

                var result = await getLeads.ExecuteAsync(
                    companyId,
                    pageNumber,
                    pageSize,
                    search,
                    pipelineId,
                    stageId,
                    cancellationToken);

                return Ok(result);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateLeadRequest request,
            CancellationToken cancellationToken)
        {
            var companyId = Guid.Parse(
                 "11111111-1111-1111-1111-111111111111");

            try
            {
                var result = await updateLead.ExecuteAsync(
                      id,
                      request,
                      companyId,
                      cancellationToken);

                if (result is null)
                    return NotFound();

                //custom
                //if (result is null)
                //    return NotFound(new { message = "Lead not found." });

                return Ok(result);
            }
            catch (ArgumentException ex) 
            {
                return BadRequest(new { message = ex.Message });

            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(
            Guid id,
            CancellationToken cancellationToken)
        {
            var companyId = Guid.Parse(
        "11111111-1111-1111-1111-111111111111");

            try
            {
                var deleted = await deleteLead.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

                if (!deleted)
                    return NotFound();

                return NoContent();
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }    

        }


        [HttpPost("{id:guid}/convert")]
        public async Task<IActionResult> Convert(
            Guid id,
            ConvertLeadRequest request,
            CancellationToken cancellationToken)
        {
            var companyId = Guid.Parse(
                "11111111-1111-1111-3333-111111111111");
            try
            {
                var result = await convertLead.ExecuteAsync(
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
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

    }
}
