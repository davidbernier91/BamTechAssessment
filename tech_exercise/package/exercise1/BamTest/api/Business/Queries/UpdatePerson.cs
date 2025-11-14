using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;



namespace StargateAPI.Business.Commands;

public class UpdatePersonByName : IRequest<UpdatePersonByNameResult>
{
    public required string Name { get; set; }
    public string? CurrentRank { get; set; }
    public string? CurrentDutyTitle { get; set; }
    public DateTime? CareerStartDate { get; set; }
    public DateTime? CareerEndDate { get; set; }
}

public class UpdatePersonByNameHandler : IRequestHandler<UpdatePersonByName, UpdatePersonByNameResult>
{
    private readonly StargateContext _context;

    public UpdatePersonByNameHandler(StargateContext context)
    {
        _context = context;
    }

    public async Task<UpdatePersonByNameResult> Handle(UpdatePersonByName request, CancellationToken cancellationToken)
    {
        var result = new UpdatePersonByNameResult();

        // Get the PersonId
        var personIdQuery = @"SELECT Id FROM [Person] WHERE Name = @Name";
        var personId = await _context.Connection.QueryFirstOrDefaultAsync<int?>(personIdQuery, new { request.Name });

    //    var personId = await _context.People
    //.FirstOrDefaultAsync(p => p.Name == personIdQuery, cancellationToken);


        if (personId == null)
        {
            result.Success = false;
            result.Message = "Person not found.";
            return result;
        }

        // Build dynamic update query based on non-null values
        var setClauses = new List<string>();
        var parameters = new DynamicParameters();
        parameters.Add("@PersonId", personId);

        if (request.CurrentRank != null)
        {
            setClauses.Add("CurrentRank = @CurrentRank");
            parameters.Add("@CurrentRank", request.CurrentRank);
        }

        if (request.CurrentDutyTitle != null)
        {
            setClauses.Add("CurrentDutyTitle = @CurrentDutyTitle");
            parameters.Add("@CurrentDutyTitle", request.CurrentDutyTitle);
        }

        if (request.CareerStartDate.HasValue)
        {
            setClauses.Add("CareerStartDate = @CareerStartDate");
            parameters.Add("@CareerStartDate", request.CareerStartDate.Value);
        }

        if (request.CareerEndDate.HasValue)
        {
            setClauses.Add("CareerEndDate = @CareerEndDate");
            parameters.Add("@CareerEndDate", request.CareerEndDate.Value);
        }

        if (setClauses.Count == 0)
        {
            result.Success = false;
            result.Message = "No fields to update.";
            return result;
        }

        var updateQuery = $@"
        UPDATE [AstronautDetail]
        SET {string.Join(", ", setClauses)}
        WHERE PersonId = @PersonId";

        var recordUpdate = await _context.Connection.ExecuteAsync(updateQuery, parameters);

        result.Success = recordUpdate > 0;
        result.Message = recordUpdate > 0 ? "Update successful." : "Person not found.";

        var RecordUpdate = await _context.Connection.ExecuteAsync(updateQuery, new
        {
            PersonId = personId,
            request.CurrentRank,
            request.CurrentDutyTitle,
            request.CareerStartDate,
            request.CareerEndDate
        });

        result.Success = RecordUpdate > 0;
        result.Message = RecordUpdate > 0 ? "Update successful." : "No changes made.";

        return result;
    }
}

public class UpdatePersonByNameResult : BaseResponse
{
    public PersonAstronaut? Person { get; set; }
}
   