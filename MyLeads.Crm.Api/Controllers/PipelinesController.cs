using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyLeads.Crm.Application.DTOs;
using MyLeads.Crm.Application.Features.Pipelines.Commands;
using MyLeads.Crm.Application.Features.Pipelines.Queries;
using MyLeads.Crm.Application.Interfaces;
using MyLeads.Crm.Infrastructure.Repositories;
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
        UpdatePipeline updatePipeline) : ControllerBase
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
                var companyId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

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
            var companyId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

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
            var companyId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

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
            var companyId = Guid.Parse(
                "11111111-1111-1111-1111-111111111111");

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
    }
}
