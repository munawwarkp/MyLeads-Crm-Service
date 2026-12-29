using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Pipelines.Commands;
using MyLeads.Crm.Application.Features.Pipelines.Queries;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Infrastructure.Repositories;
using RabbitMQ.Client;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MyLeads.Crm.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PipelinesController(
        IDefaultPipelineService defaultPipelineService,
        CreatePipeline createPipeline,
        GetPipelines getPipelines,
        GetPipelineById getPipelineById,
        UpdatePipeline updatePipeline,
        CreatePipelineStage createPipelineStage,
        GetPipelineStages getPipelineStages) : ControllerBase
    {
        //company ID must come from a trusted authenticated company context
        [HttpPost("initialize/{companyId:guid}")]
        public async Task<IActionResult> Initialize(
            Guid companyId,
            CancellationToken cancellationToken)
        {
            await defaultPipelineService.CreateDefaultPipelinesAsync(
                companyId,
                cancellationToken);

            return Ok(new
            {
                message = "Default pipelines initialized successfully."
            });
        }


        [HttpPost]
        public async Task<IActionResult> Create(
            CreatePipelineRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var (companyId, userId) = GetCurrentUserContext();


                var result = await createPipeline.ExecuteAsync(
                    request,
                    companyId,
                    cancellationToken);

                return Ok(result);

                //return CreatedAtAction(
                //    nameof(GetById),
                //    new { id = result.Id },
                //    result);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
            catch (DbUpdateException ex)
             when (ex.InnerException is SqlException sqlException
                   && (sqlException.Number == 2601 ||
                       sqlException.Number == 2627))
            {
                return Conflict(new
                {
                    message = "A pipeline with this name and type already exists."
                });
            }

        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();


            var result = await getPipelines.ExecuteAsync(
                companyId,
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();


            var result = await getPipelineById.ExecuteAsync(
                id,
                companyId,
                cancellationToken);

            if (result is null)
                return NotFound(new
                {
                    message = "Pipeline not found."
                });

            return Ok(result);
        }

        [HttpPatch("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            UpdatePipelineRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();


            try
            {
                var result = await updatePipeline.ExecuteAsync(
                    id,
                    request,
                    companyId,
                    cancellationToken);

                if (result is null)
                    return NotFound(new
                    {
                        message = "Pipeline not found."
                    });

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

        [HttpPost("{pipelineId:guid}/stages")]
        public async Task<IActionResult> CreateStage(
            Guid pipelineId,
            CreatePipelineStageRequest request,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            try
            {
                var result = await createPipelineStage.ExecuteAsync(
                  pipelineId,
                  request,
                  companyId,
                  cancellationToken);

                return StatusCode(
                    StatusCodes.Status201Created,
                    result);

                //return CreatedAtAction(
                //    nameof(GetById),
                //    new { id = pipelineId },
                //    result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }


        [HttpGet("{pipelineId:guid}/stages")]
        public async Task<IActionResult> GetStages(
            Guid pipelineId,
            CancellationToken cancellationToken)
        {
            var (companyId, userId) = GetCurrentUserContext();

            var result = await getPipelineStages.ExecuteAsync(
               pipelineId,
               companyId,
               cancellationToken);

            if (result is null)
            {
                return NotFound(new
                {
                    message = "Pipeline not found."
                });
            }

            return Ok(result);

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
