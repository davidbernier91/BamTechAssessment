using MediatR;
using Microsoft.AspNetCore.Mvc;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Dtos;
using StargateAPI.Business.Queries;
using System.Net;

namespace StargateAPI.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PersonController> _logger;
        public PersonController(IMediator mediator, ILogger<PersonController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("all-personel")]
        public async Task<IActionResult> GetPeople()
        {
            try
            {
                _logger.LogInformation("hello world");
                var result = await _mediator.Send(new GetPeople()
                {
                });
                await _mediator.Send(new CreateLog()
                {
                    Message = "Fetched all personel Succesffully"
                });
                return this.GetResponse(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.ToString());
                return this.GetResponse(new BaseResponse()
                {
                    Message = ex.Message,
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }

        [HttpGet("{name}")]
        public async Task<IActionResult> GetPersonByName(string name)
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
        public async Task<IActionResult> CreatePerson([FromBody] string name)
        {
            try
            {
                var result = await _mediator.Send(new CreatePerson()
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


        [HttpPatch("updatePerson")]
        public async Task<IActionResult> UpdatePerson(
            //string name, 
            [FromBody] PersonAstronaut updatedPerson)
        {
            try
            {
                if (updatedPerson == null)
                {
                    return this.GetResponse(new BaseResponse
                    {
                        Message = "Request body cannot be empty.",
                        Success = false,
                        ResponseCode = (int)HttpStatusCode.BadRequest
                    });
                }

                // Check if the person exists
                var getResult = await _mediator.Send(new GetPersonByName
                {
                    Name = updatedPerson.Name
                });

                if (getResult == null)
                {
                    return this.GetResponse(new BaseResponse
                    {
                        Message = $"Person with name '{updatedPerson.Name}' not found.",
                        Success = false,
                        ResponseCode = (int)HttpStatusCode.NotFound
                    });
                }

                // Prepare update command with only non-null fields
                var updateCommand = new UpdatePersonByName
                {
                    Name = updatedPerson.Name,
                    CurrentRank = string.IsNullOrWhiteSpace(updatedPerson.CurrentRank) ? null : updatedPerson.CurrentRank,
                    CurrentDutyTitle = string.IsNullOrWhiteSpace(updatedPerson.CurrentDutyTitle) ? null : updatedPerson.CurrentDutyTitle,
                    CareerStartDate = updatedPerson.CareerStartDate,
                    CareerEndDate = updatedPerson.CareerEndDate
                };

                var updateResult = await _mediator.Send(updateCommand);

                if (!updateResult.Success)
                {
                    return this.GetResponse(updateResult);
                }

                await _mediator.Send(new CreateLog
                {
                    Message = $"Updated person '{updatedPerson.Name}' successfully"
                });

                return this.GetResponse(updateResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating person '{Name}'", updatedPerson.Name);
                return this.GetResponse(new BaseResponse
                {
                    Message = "An unexpected error occurred.",
                    Success = false,
                    ResponseCode = (int)HttpStatusCode.InternalServerError
                });
            }
        }
    }
    }