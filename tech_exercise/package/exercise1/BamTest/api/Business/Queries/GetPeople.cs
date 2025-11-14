using Dapper;
using MediatR;
using StargateAPI.Business.Data;
using StargateAPI.Business.Dtos;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Queries;

public class GetPeople : IRequest<GetPeopleResult>
{

}

public class GetPeopleHandler : IRequestHandler<GetPeople, GetPeopleResult>
{
    public readonly StargateContext _context;
    public GetPeopleHandler(StargateContext context)
    {
        _context = context;
    }
    public async Task<GetPeopleResult> Handle(GetPeople request, CancellationToken cancellationToken)

    //Parameterized query: Even though no parameters are used, passing an empty object ensures Dapper treats it as a parameterized query.

    //Avoids string interpolation: Prevents accidental injection if the query is modified later to include user input.

    //Multi-line string with @: Improves readability and reduces risk of malformed SQL.
    {
        var result = new GetPeopleResult();

        var query = @"
                        SELECT 
                            a.Id AS PersonId, 
                            a.Name, 
                            b.CurrentRank, 
                            b.CurrentDutyTitle, 
                            b.CareerStartDate, 
                            b.CareerEndDate 
                        FROM [Person] a 
                        LEFT JOIN [AstronautDetail] b ON b.PersonId = a.Id";



        // Use an empty anonymous object for parameters to enforce parameterization
        var people = await _context.Connection.QueryAsync<PersonAstronaut>(query, new { });
        result.People = people.ToList();
        return result;
    }

}

public class GetPeopleResult : BaseResponse
{
    public List<PersonAstronaut> People { get; set; } = new List<PersonAstronaut> { };

}
