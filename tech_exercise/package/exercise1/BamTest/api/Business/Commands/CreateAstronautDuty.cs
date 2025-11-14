using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Commands;

public class CreateAstronautDuty : IRequest<CreateAstronautDutyResult>
{
    public required string Name { get; set; }
    public required string Rank { get; set; }
    public required string DutyTitle { get; set; }
    public DateTime DutyStartDate { get; set; }
}

public class CreateAstronautDutyPreProcessor : IRequestPreProcessor<CreateAstronautDuty>
{
    private readonly StargateContext _context;
   

    public CreateAstronautDutyPreProcessor(StargateContext context)
    {
        _context = context;
    }

    public async Task Process(CreateAstronautDuty request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BadHttpRequestException("Name is required.");

        var personExists = await _context.People
            .AsNoTracking()
            .AnyAsync(p => p.Name == request.Name);

        if (!personExists)
            throw new BadHttpRequestException($"Person with name '{request.Name}' not found.");

        var duplicateDutyExists = await _context.AstronautDuties
            .AsNoTracking()
            .AnyAsync(d => d.DutyTitle == request.DutyTitle && d.DutyStartDate.Date == request.DutyStartDate.Date, cancellationToken);

        if (duplicateDutyExists)
            throw new BadHttpRequestException("An astronaut duty with the same title and start date already exists.");
    }
}

public class CreateAstronautDutyHandler : IRequestHandler<CreateAstronautDuty, CreateAstronautDutyResult>
{
    private readonly StargateContext _context;
    private const string RetiredMarker = "RETIRED";

    public CreateAstronautDutyHandler(StargateContext context)
    {
        _context = context;
    }

    public async Task<CreateAstronautDutyResult> Handle(CreateAstronautDuty request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new BadHttpRequestException("Name is required.");

        // Load person by name
        var person = await _context.People
            .FirstOrDefaultAsync(p => p.Name == request.Name, cancellationToken);

        if (person is null)
            throw new BadHttpRequestException($"Person with name '{request.Name}' not found.");

        // Load or create AstronautDetail
        var astronautDetail = await _context.AstronautDetails
            .FirstOrDefaultAsync(ad => ad.PersonId == person.Id, cancellationToken);

        if (astronautDetail is null)
        {
            astronautDetail = new AstronautDetail
            {
                PersonId = person.Id,
                CurrentDutyTitle = request.DutyTitle,
                CurrentRank = request.Rank,
                CareerStartDate = request.DutyStartDate.Date,
                CareerEndDate = request.DutyTitle == RetiredMarker ? request.DutyStartDate.Date : null
            };
            await _context.AstronautDetails.AddAsync(astronautDetail, cancellationToken);
        }
        else
        {
            astronautDetail.CurrentDutyTitle = request.DutyTitle;
            astronautDetail.CurrentRank = request.Rank;
            astronautDetail.CareerEndDate = request.DutyTitle == RetiredMarker
                ? request.DutyStartDate.AddDays(-1).Date
                : astronautDetail.CareerEndDate;
            _context.AstronautDetails.Update(astronautDetail);
        }

        // Update previous duty end date if any
        var previousDuty = await _context.AstronautDuties
            .Where(d => d.PersonId == person.Id)
            .OrderByDescending(d => d.DutyStartDate)
            .FirstOrDefaultAsync(cancellationToken);

        if (previousDuty != null)
        {
            previousDuty.DutyEndDate = request.DutyStartDate.AddDays(-1).Date;
            _context.AstronautDuties.Update(previousDuty);
        }

        // Add new duty
        var newAstronautDuty = new AstronautDuty
        {
            PersonId = person.Id,
            Rank = request.Rank,
            DutyTitle = request.DutyTitle,
            DutyStartDate = request.DutyStartDate.Date,
            DutyEndDate = null
        };

        await _context.AstronautDuties.AddAsync(newAstronautDuty, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return new CreateAstronautDutyResult
        {
            Id = newAstronautDuty.Id,
            Success = true,
            Message = "Astronaut duty created."
        };
    }
}

public class CreateAstronautDutyResult : BaseResponse
{
    public int? Id { get; set; }
}
