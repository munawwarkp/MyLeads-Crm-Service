using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Deals.Commands;
using MyLeads.Crm.Application.Features.Deals.Queries;
using MyLeads.Crm.Application.Features.Leads.Commands;
using MyLeads.Crm.Domain.Entities;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealController(
        CreateDeal createDeal,
        GetDealById getDealById,
        GetDeals getDeals,
        UpdateDeal updateDeal,
        DeleteDeal deleteDeal,
        GetDealStageHistory getDealStageHistory,
        ReopenDeal reopenDeal,
        GetDealReopenHistory getDealReopenHistory) : ControllerBase
    {
        private readonly Guid companyId =
           Guid.Parse("11111111-1111-1111-1111-111111111111");

        [HttpPost]
        public async Task<IActionResult> Create(
           CreateDealRequest request,
           CancellationToken cancellationToken)
        {
            try
            {
                var result = await createDeal.ExecuteAsync(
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
            catch(InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var result = await getDealById.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

            if (result == null)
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
                var result = await getDeals.ExecuteAsync(
                    companyId,
                    pageNumber,
                    pageSize,
                     search,
                    pipelineId,
                    stageId,
                    cancellationToken);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdateDealRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await updateDeal.ExecuteAsync(
                        id,
                        request,
                        companyId,
                        cancellationToken);

                if (result == null)
                    return NotFound();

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

            var deleted = await deleteDeal.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

            if (!deleted)
                return NotFound();

            return NoContent();

        }

        [HttpGet("{id:guid}/stage-history")]
        public async Task<IActionResult> GetStageHistory(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await getDealStageHistory.ExecuteAsync(
                      id,
                      companyId,
                      cancellationToken);

                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("{id:guid}/reopen")]
        public async Task<IActionResult> Reopen(
            Guid id,
            ReOpenDealRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await reopenDeal.ExecuteAsync(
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
            catch(InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpGet("{id:guid}/reopen-history")]
        public async Task<IActionResult> GetReopenHistory(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await getDealReopenHistory.ExecuteAsync(
                   id,
                   companyId,
                   cancellationToken);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
