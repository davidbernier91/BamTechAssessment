//using Dapper;
//using MediatR;
//using MediatR.Pipeline;
//using Microsoft.EntityFrameworkCore;
//using StargateAPI.Business.Commands;
//using StargateAPI.Business.Data;
//using StargateAPI.Business.Dtos;
//using StargateAPI.Controllers;

//namespace StargateAPI.Business.Queries;

//public class CreateAstronautDuty : IRequest<CreateAstronautDutyResult>
//{
//    public required string Name { get; set; }
//    public required string CurrentRank { get; set; }
//    public required string CurrentDutyTitle { get; set; }
//    public required DateTime CareerStartDate { get; set; }
//    public DateTime? CareerEndDate { get; set; }
//}
//public class CreateAstronautDutyProcessor : IRequestPreProcessor<CreateAstronautDuty>
//{
//    private readonly StargateContext _context;
//    public CreateAstronautDutyProcessor(StargateContext context)
//    {
//        _context = context;
//    }
//    public Task Process(CreatePerson request, CancellationToken cancellationToken)
//    {
//        var astronautDuty = _context.AstronautDuties.AsNoTracking().FirstOrDefault(z => z.Person.Name == request.Name);

//        if (astronautDuty is not null) throw new BadHttpRequestException("Bad Request");

//        return Task.CompletedTask;
//    }
//}

//public class CreateAstronautDutyHandler : IRequestHandler<CreateAstronautDuty, CreateAstronautDutyResult>
//{
//    private readonly StargateContext _context;

//    public CreateAstronautDutyHandler(StargateContext context)
//    {
//        _context = context;
//    }
//    public async Task<CreateAstronautDutyResult> Handle(CreateAstronautDuty request, CancellationToken cancellationToken)
//    {

//        var newAstroDuty = new AstronautDuty()
//        {
            
//        };

//        await _context.AstronautDuties.AddAsync(newAstroDuty);

//        await _context.SaveChangesAsync();

//        return new CreateAstronautDutyResult()
//        {
//            Id = newAstroDuty.Id,
//            ResponseCode = 201,
            


//        };

//    }
//}

//public class CreateAstronautDutyResult : BaseResponse
//{
//    public int Id { get; set; }
    
//}
