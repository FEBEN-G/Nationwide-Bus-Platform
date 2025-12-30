using BusPlatform.Shared.Domain.Common;
using Support.Domain.ValueObjects;

namespace Support.Domain.Entities;

public class DisputeMessage : BaseEntity
{
    public Guid DisputeId { get; private set; }
    public SenderRole SenderRole { get; private set; } = default!;
    public string MessageText { get; private set; } = default!;
    public bool IsInternal { get; private set; }
    
    private DisputeMessage() { }
    
    public DisputeMessage(Guid disputeId, SenderRole senderRole, string messageText, bool isInternal = false)
    {
        DisputeId = disputeId;
        SenderRole = senderRole;
        MessageText = messageText;
        IsInternal = isInternal;
    }
}
