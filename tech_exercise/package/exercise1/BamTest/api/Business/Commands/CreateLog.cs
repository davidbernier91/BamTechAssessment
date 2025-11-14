using MediatR;
using MediatR.Pipeline;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Data;
using StargateAPI.Controllers;

namespace StargateAPI.Business.Commands
{
    public class CreateLog : IRequest<CreateLogResult>
    {
        public required string Message { get; set; } = string.Empty;
    }

    public class CreateLogPreProcessor : IRequestPreProcessor<CreateLog>
    {
        private readonly StargateContext _context;
        public CreateLogPreProcessor(StargateContext context)
        {
            _context = context;
        }
        public Task Process(CreateLog request, CancellationToken cancellationToken)
        {
            var Log = _context.Logs.AsNoTracking().FirstOrDefault(z => z.Message == request.Message);

            if (Log is not null) throw new BadHttpRequestException("Bad Request");

            return Task.CompletedTask;
        }
    }

    public class CreateLogHandler : IRequestHandler<CreateLog, CreateLogResult>
    {
        private readonly StargateContext _context;

        public CreateLogHandler(StargateContext context)
        {
            _context = context;
        }
        public async Task<CreateLogResult> Handle(CreateLog request, CancellationToken cancellationToken)
        {

            var newLog = new Data.Log()
            {
                Message = request.Message
            };

            await _context.Logs.AddAsync(newLog);

            await _context.SaveChangesAsync();

            return new CreateLogResult()
            {
                Id = newLog.Id
            };

        }
    }

    public class CreateLogResult : BaseResponse
    {
        public int Id { get; set; }
    }
}
