using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Lead.Commands;
using MyLeads.Crm.Application.Features.Leads.Commands;
using MyLeads.Crm.Application.Features.Leads.Queries;
using System.ComponentModel.Design;
using System.Security.Claims;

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
        ConvertLead convertLead,
        AssignLead assignLead) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
           CreateLeadRequest request,
           CancellationToken cancellationToken)
        {
            //var companyId = Guid.Parse(
            //   "11111111-1111-1111-3333-111111111111");
            var (companyId, userId) = GetCurrentUserContext();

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
            var (companyId, userId) = GetCurrentUserContext();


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
                //var companyId = Guid.Parse(
                //"11111111-1111-1111-1111-111111111111");

                var (companyId, userId) = GetCurrentUserContext();

                var canViewAll = User.HasClaim("permission", "Leads.ViewAll");

                Guid? assignedUserId = canViewAll ? null : userId;

                var result = await getLeads.ExecuteAsync(
                    companyId,
                    assignedUserId,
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
            var (companyId, userId) = GetCurrentUserContext();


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
            var (companyId, userId) = GetCurrentUserContext();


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
        [Authorize(Policy = "Leads.Convert")]

        public async Task<IActionResult> Convert(
            Guid id,
            ConvertLeadRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var canViewAll = User.HasClaim("permission", "Leads.ViewAll");

                var result = await convertLead.ExecuteAsync(
                    id,
                    request,
                    companyId,
                    userId,
                    canViewAll,
                    cancellationToken);

                if (result is null)
                    return NotFound();

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(
                   StatusCodes.Status403Forbidden,
                   new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }


        [HttpPut("{id:guid}/assign")]
        [Authorize(Policy = "Leads.Assign")]
        public async Task<IActionResult> Assign(
            Guid id,
            AssignLeadRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var assigned = await assignLead.ExecuteAsync(
                    id,
                    request,
                    companyId,
                    cancellationToken);

                if (!assigned)
                    return NotFound();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (HttpRequestException)
            {
                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    new { message = "Identity service is currently unavailable." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }






        private (Guid CompanyId, Guid UserId) GetCurrentUserContext()
        {
            var companyId = Guid.Parse(
                User.FindFirst("CompanyId")!.Value);

            //var userId = Guid.Parse(
            //    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var userId = Guid.Parse(
                User.FindFirst("sub")?.Value
                ?? User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            return (companyId, userId);
        }

    }
}
