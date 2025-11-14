using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;
using System.Net;

namespace StargateAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class AstronautDutyController : ControllerBase
{
    private readonly IMediator _mediator;
    public AstronautDutyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{name}")]
    public async Task<IActionResult> GetAstronautDutiesByName(string name)
    {
        try
        {
            var result = await _mediator.Send(new GetPersonByName()
            {
                Name = name
            });

            return this.GetResponse(result);
        }
        catch (Exception ex)
        {
            return this.GetResponse(new BaseResponse()
            {
                Message = ex.Message,
                Success = false,
                ResponseCode = (int)HttpStatusCode.InternalServerError
            });
        }            
    }



    [HttpPost("")]
    public async Task<IActionResult> CreateAstronautDuty( [FromBody] CreateAstronautDuty request)
    {
        try
        {
            var result = await _mediator.Send(new CreateAstronautDuty()
            {
                Name = request.Name,
                DutyTitle = request.DutyTitle,
                Rank = request.Rank,
                DutyStartDate = request.DutyStartDate
            });

            return this.GetResponse(result);
        }
        catch (BadHttpRequestException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            // Log the exception if needed
            return StatusCode(500, new { error = "An unexpected error occurred.", details = ex.Message });
        }
    }


}