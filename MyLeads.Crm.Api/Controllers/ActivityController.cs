using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Activities.Commands;
using MyLeads.Crm.Application.Features.Activities.Queries;
using System.Security.Claims;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController(
        CreateActivity createActivity,
        GetActivityById getActivityById,
        GetAllActivities getAllActivities,
        UpdateActivity updateActivity,
        DeleteActivity deleteActivity) : ControllerBase
    {
        //private readonly Guid companyId =
        //  Guid.Parse("e1325268-636f-44c3-87df-438d6c540534");

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateActivityRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await createActivity.ExecuteAsync(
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

            var result = await getActivityById.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

            if (result is null)
                return NotFound(new { message = "Activity not found." });

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await getAllActivities.ExecuteAsync(
                  companyId,
                  pageNumber,
                  pageSize,
                  search,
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
            UpdateActivityRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await updateActivity.ExecuteAsync(
                       id,
                       request,
                       companyId,
                       cancellationToken);

                if (result is null)
                    return NotFound(new { message = "Activity not found." });

                return Ok(result);
            }
            catch(ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });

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
                var deleted = await deleteActivity.ExecuteAsync(
                    id,
                    companyId,
                    cancellationToken);

                if (!deleted)
                    return NotFound(new { message = "Activity not found." });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }






        private (Guid CompanyId, Guid UserId) GetCurrentUserContext()
        {
            //var companyId = Guid.Parse(
            //    User.FindFirst("CompanyId")!.Value);

            ////var userId = Guid.Parse(
            ////    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            //var userId = Guid.Parse(
            //    User.FindFirst("sub")?.Value
            //    ?? User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            //return (companyId, userId);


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
