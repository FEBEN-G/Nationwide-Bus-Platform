using MediatR;
using Support.Domain.Aggregates;
using Support.Domain.Interfaces.IRepositories;
using Support.Domain.ValueObjects;

namespace Support.Application.Commands.OpenDispute;

public class OpenDisputeCommandHandler : IRequestHandler<OpenDisputeCommand, Guid>
{
    private readonly IDisputeRepository _repository;

    public OpenDisputeCommandHandler(IDisputeRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(OpenDisputeCommand request, CancellationToken cancellationToken)
    {
        // Simple factory logic mapping string to VO
        DisputeReason reasonVo = request.Reason switch 
        {
            "LateBus" => DisputeReason.LateBus(),
            "LostLuggage" => DisputeReason.LostLuggage(),
            "RudeStaff" => DisputeReason.RudeStaff(),
            "PaymentIssue" => DisputeReason.PaymentIssue(),
             _ => DisputeReason.Other(request.Reason)
        };
        
        var dispute = new Dispute(request.BookingId, request.PassengerId, reasonVo, request.Description);
        
        await _repository.AddAsync(dispute);
        
        return dispute.Id;
    }
}
